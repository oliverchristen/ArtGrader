using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace ArtGrader.Web.PhoneUpload;

public sealed record NetworkCandidate(
    IPAddress Address,
    string InterfaceName,
    NetworkInterfaceType Type,
    bool HasGateway
);

/// <summary>Finds the address under which a phone in the same network can reach this computer.</summary>
public static class LanAddresses
{
    // Networks of virtual machines, containers and similar, which a phone cannot reach.
    private static readonly string[] VirtualNames =
    [
        "vethernet",
        "virtualbox",
        "vmware",
        "hyper-v",
        "docker",
        "wsl",
        "vboxnet",
        "bridge",
        "loopback",
    ];

    public static bool IsPrivate(IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork)
        {
            return false;
        }
        var b = address.GetAddressBytes();
        return b[0] == 10
            || (b[0] == 172 && b[1] is >= 16 and <= 31)
            || (b[0] == 192 && b[1] == 168);
    }

    /// <summary>The usable addresses, the most likely one first.</summary>
    public static IReadOnlyList<IPAddress> Choose(IEnumerable<NetworkCandidate> candidates) =>
        [
            .. candidates
                .Where(c => IsPrivate(c.Address))
                .Where(c =>
                    !VirtualNames.Any(v =>
                        c.InterfaceName.Contains(v, StringComparison.OrdinalIgnoreCase)
                    )
                )
                .OrderByDescending(c => c.HasGateway)
                .ThenByDescending(c => c.Type == NetworkInterfaceType.Wireless80211)
                .Select(c => c.Address)
                .Distinct(),
        ];

    public static IReadOnlyList<IPAddress> Find()
    {
        var candidates = new List<NetworkCandidate>();
        foreach (var network in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (
                network.OperationalStatus != OperationalStatus.Up
                || network.NetworkInterfaceType == NetworkInterfaceType.Loopback
            )
            {
                continue;
            }
            IPInterfaceProperties properties;
            try
            {
                properties = network.GetIPProperties();
            }
            catch (NetworkInformationException)
            {
                continue;
            }
            var hasGateway = properties.GatewayAddresses.Any(g =>
                g.Address.AddressFamily == AddressFamily.InterNetwork
                && !g.Address.Equals(IPAddress.Any)
            );
            var name = $"{network.Name} {network.Description}";
            candidates.AddRange(
                properties.UnicastAddresses.Select(a => new NetworkCandidate(
                    a.Address,
                    name,
                    network.NetworkInterfaceType,
                    hasGateway
                ))
            );
        }
        return Choose(candidates);
    }
}
