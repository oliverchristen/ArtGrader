using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace ArtGrader.Web.PhoneUpload;

public enum FirewallState
{
    Open,
    Blocked,
}

public enum FirewallChange
{
    Allowed,
    Cancelled,
    Failed,
}

/// <summary>A firewall profile of Windows: Domain, Private or Public.</summary>
public sealed record FirewallProfile(string Name, bool Enabled, bool AllowsInboundByDefault);

/// <summary>A firewall rule for ArtGrader's program. Profiles is "Any" or a list such as "Private, Public".</summary>
public sealed record FirewallRule(bool Enabled, bool Inbound, bool Allow, string Profiles);

/// <summary>What the firewall knows: its profiles, the categories of the connected networks and the rules for ArtGrader.</summary>
public sealed record FirewallSnapshot(
    IReadOnlyList<FirewallProfile> Profiles,
    IReadOnlyList<string> Networks,
    IReadOnlyList<FirewallRule> Rules
);

public static class FirewallRules
{
    /// <summary>Whether a phone in a connected network can reach ArtGrader.</summary>
    public static FirewallState Evaluate(FirewallSnapshot snapshot)
    {
        foreach (var profile in snapshot.Networks.Select(ProfileOf).Distinct())
        {
            var setting = snapshot.Profiles.FirstOrDefault(p =>
                p.Name.Equals(profile, StringComparison.OrdinalIgnoreCase)
            );
            if (setting is null || !setting.Enabled)
            {
                continue;
            }
            var rules = snapshot
                .Rules.Where(r => r.Enabled && r.Inbound && Covers(r, profile))
                .ToList();
            // As in Windows, a block rule wins over an allow rule.
            if (
                rules.Any(r => !r.Allow)
                || (!setting.AllowsInboundByDefault && !rules.Any(r => r.Allow))
            )
            {
                return FirewallState.Blocked;
            }
        }
        return FirewallState.Open;
    }

    // Network categories are Public, Private and DomainAuthenticated; the profiles are Public, Private and Domain.
    private static string ProfileOf(string network) =>
        network.StartsWith("Domain", StringComparison.OrdinalIgnoreCase) ? "Domain" : network;

    private static bool Covers(FirewallRule rule, string profile) =>
        rule.Profiles.Equals("Any", StringComparison.OrdinalIgnoreCase)
        || rule.Profiles.Split(',', StringSplitOptions.TrimEntries)
            .Contains(profile, StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// The phone has to connect to this computer. Windows blocks that unless a rule allows ArtGrader, and on many computers
/// it does not even ask. ArtGrader reads the firewall without special rights and, when the teacher agrees, adds the
/// rule through the Windows administrator prompt.
/// </summary>
/// <param name="readTimeout">
/// How long a read may take. The first read on a fresh Windows loads the firewall module in PowerShell, which on a CI
/// runner can take longer than the default.
/// </param>
public sealed class WindowsFirewall(ILogger<WindowsFirewall> logger, TimeSpan? readTimeout = null)
{
    public const string RuleName = "ArtGrader";
    private static readonly TimeSpan DefaultReadTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan ChangeTimeout = TimeSpan.FromMinutes(2);
    private const int Cancelled = 1223;

    // PowerShell reports enum names such as "True", "Inbound" or "Allow", the same in every Windows language.
    public static string ReadScript(string program) => $$"""
        $ErrorActionPreference = 'Stop'
        $program = {{Quote(program)}}
        $profiles = @(Get-NetFirewallProfile -PolicyStore ActiveStore | ForEach-Object {
            @{ Name = "$($_.Name)"; Enabled = "$($_.Enabled)"; DefaultInboundAction = "$($_.DefaultInboundAction)" } })
        $networks = @(Get-NetConnectionProfile -ErrorAction SilentlyContinue | ForEach-Object { "$($_.NetworkCategory)" })
        $rules = @(Get-NetFirewallApplicationFilter -PolicyStore ActiveStore | Where-Object { $_.Program -eq $program } |
            Get-NetFirewallRule | ForEach-Object {
                @{ Enabled = "$($_.Enabled)"; Direction = "$($_.Direction)"; Action = "$($_.Action)"; Profile = "$($_.Profile)" } })
        @{ Profiles = $profiles; Networks = $networks; Rules = $rules } | ConvertTo-Json -Depth 4 -Compress
        """;

    // Removes the block rules Windows adds when someone clicked «Cancel» in its own prompt, then allows ArtGrader.
    public static string AllowScript(string program) => $$"""
        $ErrorActionPreference = 'Stop'
        $program = {{Quote(program)}}
        Get-NetFirewallApplicationFilter -PolicyStore PersistentStore | Where-Object { $_.Program -eq $program } |
            Get-NetFirewallRule | Where-Object { "$($_.Direction)" -eq 'Inbound' } | Remove-NetFirewallRule
        New-NetFirewallRule -DisplayName '{{RuleName}}' -Direction Inbound -Action Allow -Protocol TCP -Program $program -Profile Private,Public | Out-Null
        """;

    public static FirewallSnapshot Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var profiles = Items(root, "Profiles")
            .Select(p => new FirewallProfile(
                Text(p, "Name"),
                Text(p, "Enabled") == "True",
                Text(p, "DefaultInboundAction") == "Allow"
            ))
            .ToList();
        var networks = Items(root, "Networks").Select(n => n.GetString() ?? "").ToList();
        var rules = Items(root, "Rules")
            .Select(r => new FirewallRule(
                Text(r, "Enabled") == "True",
                Text(r, "Direction") == "Inbound",
                Text(r, "Action") == "Allow",
                Text(r, "Profile")
            ))
            .ToList();
        return new FirewallSnapshot(profiles, networks, rules);
    }

    /// <summary>Null when the firewall cannot be read; then ArtGrader carries on as if it were open.</summary>
    public async Task<FirewallState?> CheckAsync(
        string program,
        CancellationToken cancellationToken
    )
    {
        if (!OperatingSystem.IsWindows())
        {
            return FirewallState.Open;
        }
        try
        {
            var start = PowerShell(ReadScript(program));
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            using var process = Process.Start(start)!;
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(readTimeout ?? DefaultReadTimeout);
            var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            var errors = process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            if (process.ExitCode != 0)
            {
                logger.LogWarning("Reading the firewall failed: {Error}", (await errors).Trim());
                return null;
            }
            return FirewallRules.Evaluate(Parse(await output));
        }
        catch (Exception ex)
            when (ex
                    is Win32Exception
                        or InvalidOperationException
                        or JsonException
                        or OperationCanceledException
            )
        {
            logger.LogWarning(ex, "Reading the firewall failed.");
            return null;
        }
    }

    public async Task<FirewallChange> AllowAsync(
        string program,
        CancellationToken cancellationToken
    )
    {
        var start = PowerShell(AllowScript(program));
        start.UseShellExecute = true;
        start.Verb = "runas";
        try
        {
            using var process = Process.Start(start)!;
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ChangeTimeout);
            await process.WaitForExitAsync(timeout.Token);
            if (process.ExitCode != 0)
            {
                logger.LogWarning(
                    "Allowing ArtGrader in the firewall ended with exit code {Code}.",
                    process.ExitCode
                );
                return FirewallChange.Failed;
            }
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == Cancelled)
        {
            return FirewallChange.Cancelled;
        }
        catch (Exception ex)
            when (ex is Win32Exception or InvalidOperationException or OperationCanceledException)
        {
            logger.LogWarning(ex, "Allowing ArtGrader in the firewall failed.");
            return FirewallChange.Failed;
        }
        return await CheckAsync(program, cancellationToken) == FirewallState.Blocked
            ? FirewallChange.Failed
            : FirewallChange.Allowed;
    }

    private static ProcessStartInfo PowerShell(string script) =>
        new()
        {
            FileName = "powershell.exe",
            Arguments =
                "-NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand "
                + Convert.ToBase64String(Encoding.Unicode.GetBytes(script)),
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
        };

    private static string Quote(string text) =>
        "'" + text.Replace("'", "''", StringComparison.Ordinal) + "'";

    // ConvertTo-Json writes a list with one entry as the entry itself.
    private static IEnumerable<JsonElement> Items(JsonElement root, string name) =>
        !root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null ? []
        : value.ValueKind == JsonValueKind.Array ? value.EnumerateArray().ToList()
        : [value];

    private static string Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.ToString() : "";
}
