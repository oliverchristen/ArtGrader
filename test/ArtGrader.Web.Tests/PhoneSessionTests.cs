using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using ArtGrader.Web.PhoneUpload;

namespace ArtGrader.Web.Tests;

public class PhoneSessionTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 29, 10, 0, 0, TimeSpan.Zero);
    private static readonly byte[] Key = [.. Enumerable.Range(0, 32).Select(i => (byte)i)];

    private static PhoneSession Session() => new(Guid.NewGuid(), "session1", Key, Start);

    private static byte[] Envelope(string work, byte[]? key = null, string session = "session1") =>
        PhoneUploadCrypto.Seal(
            key ?? Key,
            RandomNumberGenerator.GetBytes(12),
            "jpeg bytes"u8,
            PhoneUploadCrypto.AssociatedData(session, work)
        );

    [Fact]
    public void A_photo_with_the_key_of_the_qr_code_is_accepted()
    {
        var photo = Session().Open("work0001", Envelope("work0001"), Start.AddMinutes(1));

        Assert.Equal(PhonePhotoStatus.Accepted, photo.Status);
        Assert.Equal("jpeg bytes"u8.ToArray(), photo.Jpeg);
    }

    [Fact]
    public void A_photo_without_the_key_or_for_another_session_is_rejected()
    {
        var session = Session();

        Assert.Equal(
            PhonePhotoStatus.Rejected,
            session
                .Open("work0001", Envelope("work0001", RandomNumberGenerator.GetBytes(32)), Start)
                .Status
        );
        Assert.Equal(
            PhonePhotoStatus.Rejected,
            session.Open("work0001", Envelope("work0001", session: "other"), Start).Status
        );
        Assert.Equal(
            PhonePhotoStatus.Rejected,
            session.Open("work0002", Envelope("work0001"), Start).Status
        );
        Assert.Equal(PhonePhotoStatus.Rejected, session.Open("work0001", [1, 2, 3], Start).Status);
    }

    [Fact]
    public void A_recorded_upload_cannot_be_sent_again()
    {
        var session = Session();
        var envelope = Envelope("work0001");

        Assert.Equal(PhonePhotoStatus.Accepted, session.Open("work0001", envelope, Start).Status);
        Assert.Equal(PhonePhotoStatus.Replayed, session.Open("work0001", envelope, Start).Status);
    }

    [Theory]
    [InlineData("work0001", true)]
    [InlineData("0123456789abcdef0123456789abcdef", true)]
    [InlineData("short", false)]
    [InlineData("WORK0001", false)]
    [InlineData("../../etc", false)]
    [InlineData("0123456789abcdef0123456789abcdef0", false)]
    [InlineData(null, false)]
    public void A_work_on_the_phone_has_a_short_lowercase_id(string? work, bool valid)
    {
        Assert.Equal(valid, PhoneSession.IsValidWork(work));
        if (!valid)
        {
            Assert.Equal(
                PhonePhotoStatus.InvalidWork,
                Session().Open(work ?? "", Envelope(work ?? ""), Start).Status
            );
        }
    }

    [Fact]
    public void Photos_of_the_same_work_on_the_phone_go_into_the_same_work()
    {
        var session = Session();
        var submission = Guid.NewGuid();

        Assert.Null(session.SubmissionOf("work0001"));
        session.Added("work0001", submission, Start);

        Assert.Equal(submission, session.SubmissionOf("work0001"));
        Assert.Null(session.SubmissionOf("work0002"));
        Assert.Equal(1, session.PhotoCount);
    }

    [Fact]
    public void The_session_ends_after_30_minutes_without_photos_or_when_the_teacher_ends_it()
    {
        var session = Session();
        session.Added("work0001", Guid.NewGuid(), Start.AddMinutes(20));

        Assert.False(session.IsEnded(Start.AddMinutes(49)));
        Assert.True(session.IsEnded(Start.AddMinutes(50)));
        Assert.Equal(
            PhonePhotoStatus.Ended,
            session.Open("work0001", Envelope("work0001"), Start.AddMinutes(50)).Status
        );

        var ended = Session();
        ended.End();
        Assert.True(ended.IsEnded(Start));
    }

    [Fact]
    public void After_200_photos_no_more_are_accepted()
    {
        var session = Session();
        for (var i = 0; i < PhoneSession.MaxPhotos; i++)
        {
            session.Added("work0001", Guid.NewGuid(), Start);
        }

        Assert.Equal(
            PhonePhotoStatus.Full,
            session.Open("work0001", Envelope("work0001"), Start).Status
        );
    }

    [Fact]
    public void The_link_carries_the_key_after_the_hash_only()
    {
        var link = Session().Link("http://192.168.1.23:5081");

        var key = Convert.ToBase64String(Key).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        Assert.Equal($"http://192.168.1.23:5081/m/session1#k={key}", link);
    }

    [Fact]
    public void New_sessions_have_their_own_id_and_key()
    {
        var first = new PhoneSession(Guid.NewGuid(), Start);
        var second = new PhoneSession(Guid.NewGuid(), Start);

        Assert.NotEqual(first.Id, second.Id);
        Assert.True(first.Id.Length >= 22);
        Assert.NotEqual(first.Link("http://x"), second.Link("http://x"));
    }
}

public class LanAddressesTests
{
    [Theory]
    [InlineData("10.0.0.5", true)]
    [InlineData("172.16.4.1", true)]
    [InlineData("172.31.255.1", true)]
    [InlineData("172.32.0.1", false)]
    [InlineData("192.168.1.23", true)]
    [InlineData("169.254.3.4", false)]
    [InlineData("127.0.0.1", false)]
    [InlineData("8.8.8.8", false)]
    public void Only_addresses_of_a_local_network_count(string address, bool expected)
    {
        Assert.Equal(expected, LanAddresses.IsPrivate(IPAddress.Parse(address)));
    }

    [Fact]
    public void The_wlan_with_a_router_comes_first_and_virtual_networks_are_left_out()
    {
        var chosen = LanAddresses.Choose([
            new NetworkCandidate(
                IPAddress.Parse("172.20.0.1"),
                "vEthernet (WSL)",
                NetworkInterfaceType.Ethernet,
                false
            ),
            new NetworkCandidate(
                IPAddress.Parse("10.8.0.2"),
                "Ethernet 3",
                NetworkInterfaceType.Ethernet,
                false
            ),
            new NetworkCandidate(
                IPAddress.Parse("192.168.1.23"),
                "WLAN",
                NetworkInterfaceType.Wireless80211,
                true
            ),
            new NetworkCandidate(
                IPAddress.Parse("8.8.8.8"),
                "Public",
                NetworkInterfaceType.Ethernet,
                true
            ),
            new NetworkCandidate(
                IPAddress.Parse("192.168.56.1"),
                "VirtualBox Host-Only Network",
                NetworkInterfaceType.Ethernet,
                false
            ),
        ]);

        Assert.Equal(["192.168.1.23", "10.8.0.2"], chosen.Select(a => a.ToString()));
    }
}
