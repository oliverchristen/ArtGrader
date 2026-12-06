using ArtGrader.Web.PhoneUpload;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtGrader.Web.Tests;

public class WindowsFirewallTests
{
    private static readonly FirewallProfile[] Blocking =
    [
        new("Domain", true, false),
        new("Private", true, false),
        new("Public", true, false),
    ];

    private static FirewallSnapshot Snapshot(string network, params FirewallRule[] rules) =>
        new(Blocking, [network], rules);

    [Fact]
    public void Without_a_rule_the_firewall_blocks_the_phone()
    {
        Assert.Equal(FirewallState.Blocked, FirewallRules.Evaluate(Snapshot("Public")));
    }

    [Fact]
    public void An_allow_rule_for_the_network_type_opens_it()
    {
        Assert.Equal(
            FirewallState.Open,
            FirewallRules.Evaluate(
                Snapshot("Public", new FirewallRule(true, true, true, "Private, Public"))
            )
        );
        Assert.Equal(
            FirewallState.Open,
            FirewallRules.Evaluate(Snapshot("Private", new FirewallRule(true, true, true, "Any")))
        );
    }

    [Fact]
    public void A_rule_for_another_network_type_a_disabled_or_an_outgoing_rule_does_not_help()
    {
        Assert.Equal(
            FirewallState.Blocked,
            FirewallRules.Evaluate(
                Snapshot("Public", new FirewallRule(true, true, true, "Private"))
            )
        );
        Assert.Equal(
            FirewallState.Blocked,
            FirewallRules.Evaluate(Snapshot("Public", new FirewallRule(false, true, true, "Any")))
        );
        Assert.Equal(
            FirewallState.Blocked,
            FirewallRules.Evaluate(Snapshot("Public", new FirewallRule(true, false, true, "Any")))
        );
    }

    [Fact]
    public void A_block_rule_wins_over_an_allow_rule()
    {
        // Windows adds a block rule when someone clicked «Cancel» in its prompt.
        var state = FirewallRules.Evaluate(
            Snapshot(
                "Private",
                new FirewallRule(true, true, true, "Any"),
                new FirewallRule(true, true, false, "Private")
            )
        );

        Assert.Equal(FirewallState.Blocked, state);
    }

    [Fact]
    public void A_firewall_that_is_off_or_lets_everything_in_needs_no_rule()
    {
        FirewallProfile[] profiles =
        [
            new("Domain", true, false),
            new("Private", false, false),
            new("Public", true, true),
        ];

        Assert.Equal(
            FirewallState.Open,
            FirewallRules.Evaluate(new FirewallSnapshot(profiles, ["Private"], []))
        );
        Assert.Equal(
            FirewallState.Open,
            FirewallRules.Evaluate(new FirewallSnapshot(profiles, ["Public"], []))
        );
        Assert.Equal(
            FirewallState.Blocked,
            FirewallRules.Evaluate(new FirewallSnapshot(profiles, ["DomainAuthenticated"], []))
        );
    }

    [Fact]
    public void Every_connected_network_must_be_open()
    {
        var state = FirewallRules.Evaluate(
            new FirewallSnapshot(
                Blocking,
                ["Private", "Public"],
                [new FirewallRule(true, true, true, "Private")]
            )
        );

        Assert.Equal(FirewallState.Blocked, state);
    }

    [Fact]
    public void The_answer_of_powershell_is_read_whether_lists_have_one_entry_or_more()
    {
        const string json = """
            {"Profiles":[{"Name":"Domain","DefaultInboundAction":"Block","Enabled":"True"},{"Name":"Private","DefaultInboundAction":"NotConfigured","Enabled":"True"},{"Name":"Public","DefaultInboundAction":"Allow","Enabled":"False"}],
             "Networks":"Public",
             "Rules":{"Enabled":"True","Direction":"Inbound","Action":"Block","Profile":"Private, Public"}}
            """;

        var snapshot = WindowsFirewall.Parse(json);

        Assert.Equal(
            [
                new FirewallProfile("Domain", true, false),
                new FirewallProfile("Private", true, false),
                new FirewallProfile("Public", false, true),
            ],
            snapshot.Profiles
        );
        Assert.Equal(["Public"], snapshot.Networks);
        Assert.Equal([new FirewallRule(true, true, false, "Private, Public")], snapshot.Rules);
    }

    [Fact]
    public void The_program_path_is_quoted_safely_in_the_scripts()
    {
        const string program = @"C:\Users\O'Brien\Downloads\ArtGrader-win-x64\ArtGrader.exe";

        Assert.Contains(
            @"'C:\Users\O''Brien\Downloads\ArtGrader-win-x64\ArtGrader.exe'",
            WindowsFirewall.ReadScript(program)
        );
        var allow = WindowsFirewall.AllowScript(program);
        Assert.Contains(@"'C:\Users\O''Brien\Downloads\ArtGrader-win-x64\ArtGrader.exe'", allow);
        Assert.Contains("-Profile Private,Public", allow);
        Assert.Contains("-Direction Inbound", allow);
    }

    [Fact]
    public async Task The_firewall_of_this_computer_can_be_read()
    {
        if (!OperatingSystem.IsWindows())
        {
            Assert.Skip("Only Windows needs a firewall rule.");
        }

        // A fresh CI runner loads the firewall module slowly; this test checks that the read works, not how fast it is.
        var state = await new WindowsFirewall(
            NullLogger<WindowsFirewall>.Instance,
            readTimeout: TimeSpan.FromMinutes(3)
        ).CheckAsync(Environment.ProcessPath!, TestContext.Current.CancellationToken);

        Assert.NotNull(state);
    }
}
