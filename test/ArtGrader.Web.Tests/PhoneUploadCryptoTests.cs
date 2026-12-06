using System.Security.Cryptography;
using System.Text;
using ArtGrader.Web.PhoneUpload;

namespace ArtGrader.Web.Tests;

public class PhoneUploadCryptoTests
{
    private static byte[] Hex(string hex) => Convert.FromHexString(hex);

    [Fact]
    public void It_decrypts_the_test_vector_of_rfc_8439()
    {
        // RFC 8439, section 2.8.2.
        var key = Hex("808182838485868788898a8b8c8d8e8f909192939495969798999a9b9c9d9e9f");
        var nonce = Hex("070000004041424344454647");
        var aad = Hex("50515253c0c1c2c3c4c5c6c7");
        var ciphertext = Hex(
            "d31a8d34648e60db7b86afbc53ef7ec2a4aded51296e08fea9e2b5a736ee62d63dbea45e8ca9671282fafb69da92728b1a71de0a9e060b2905d6a5b67ecd3b3692ddbd7f2d778b8c9803aee328091b58fab324e4fad675945585808b4831d7bc3ff4def08e4b7a9de576d26586cec64b6116"
        );
        var tag = Hex("1ae10b594f09e26a7e902ecbd0600691");

        var plaintext = PhoneUploadCrypto.Open(key, [.. nonce, .. ciphertext, .. tag], aad);

        Assert.Equal(
            "Ladies and Gentlemen of the class of '99: If I could offer you only one tip for the future, sunscreen would be it.",
            Encoding.ASCII.GetString(plaintext)
        );
    }

    [Fact]
    public void It_decrypts_what_the_phone_page_encrypted()
    {
        // Made with phone-crypto.js in Node: key 00…1f, nonce a0…ab, 1000 bytes (i * 7) & 255.
        const string fromThePhone =
            "DKx2SlHF6JyYMLVZqKGfku0prTrP+foCHHdtDLWpEdWMZ/h/Usr1m97T05ApajoPGpMUXWV/EQCv253d6IEXcXE8qZvkCngB2g/UhBmri1cwrjGmUO/MwRNHPP0KRzIiPODJFTOYpyR3n4aPYDsZ/FjVrXB5Y9Dk4KP2Dtb7wkf/qnJrFQRRcr0KGfCubvXwaSX/7Ho7EHDWWLHU/c60XfjdcCckHrf6NSQq7SwKr4QnaTy46GxL0jySzn49YTcgYsW2UUy4YCcEb0i99bRTmzCf+StuQLMMld9pFI4K2oOK3Op6uvo/AuHMGh1JKV8aTPyeIGs2/lcNYlUAd2jdPGvzOr4+KPwnIlhtlgvuuTma9vqcqO8Ya1CxWLofxuTlUWC87tT5/XL3lKR+b1Gjw0ywVY2Gl1hNUBWXPOhUv+kFfg14ZoMmkLXo1/9ivfHLbokHS4MMo2sc95zig5xPClUt7b0btXZET2Kaq8uwWjd16R1PteZyyf3/wlVwU59oII70tN7GIkrVtb1XCtPn0NI86WTLGd9F/a3l6fJgcdAN5t2+nkBM5Aj3lWTuGyNiNN2vUhzQgEAKMhdET73pkInC1zPcy0IN3gljsuPA4mE0c9QpjOkHy9cFsnxD5jYKD1IAA/4uya3dUcdGOdJcYEKmbleJsfM1Omh+UUvEzKQ/+GdHGlrqzIDlgxcCPjwHRdPdItIq4RXF57OfuF4yppO+OXgwotG0zOgG9WGyu/CL+dgSpwEORtLtotM0iYz+9OwheQYk1wRSffXl0J6RArfKN6y3VwAQiwc25I9PQ6dtP/gP41w02cwd68rfUutmnRKl4AiC6EyYDcgJv9MJkmJP7N7PSEwqPGSz/hna8fqn55oKUdac4x4t7lNiE+VlWUbyadatotBvjDquD9ywyvoJg65xJQNuV55jy5m2zYbzprfYonrzyuMmghhfifehEY9Xhcvox2HF0MAPyX2MvaY+miIy/T63239XkWAPonUq3pP4Kdk43bERGCcfaESllgCI0i9/sLOA7u7AlKtUdeW8/kIIiuhhOgfHcluqxmJbnNiNnuzMIFpjQ/7hUI1KqcE85AnRejNZlqcqd8kI6Egcm6XBTk2c/OC2w/g3hJ+lC4bKfemGbtRdipt9meSbVukxXSCc+bre4U8LvytZimOcriHZV5jPlrlrRcbva5EEgRGbWPne5XZsNyxTFvhLOBhGs0RDzXIjAKPdzt70PYbDleJj1eDx5Kw50mk6SqibBYvskoyGluB9HlAn1wvSnvfjObNpH7fqkuAjsGbRWbQMY6CMMlRCbh/3jdNOEiLosUw5lFkarOXzjls5O72FD/h795Qxd7k=";
        var key = Enumerable.Range(0, 32).Select(i => (byte)i).ToArray();
        var nonce = Enumerable.Range(0xa0, 12).Select(i => (byte)i).ToArray();

        var plaintext = PhoneUploadCrypto.Open(
            key,
            [.. nonce, .. Convert.FromBase64String(fromThePhone)],
            PhoneUploadCrypto.AssociatedData("S", "G")
        );

        Assert.Equal(Enumerable.Range(0, 1000).Select(i => (byte)((i * 7) & 255)), plaintext);
    }

    [Fact]
    public void A_wrong_key_a_changed_byte_or_another_work_is_refused()
    {
        var key = RandomNumberGenerator.GetBytes(PhoneUploadCrypto.KeySize);
        var aad = PhoneUploadCrypto.AssociatedData("session", "work1");
        var envelope = PhoneUploadCrypto.Seal(
            key,
            RandomNumberGenerator.GetBytes(PhoneUploadCrypto.NonceSize),
            "photo"u8,
            aad
        );
        var changed = envelope.ToArray();
        changed[^1] ^= 1;

        Assert.ThrowsAny<CryptographicException>(() =>
            PhoneUploadCrypto.Open(RandomNumberGenerator.GetBytes(32), envelope, aad)
        );
        Assert.ThrowsAny<CryptographicException>(() => PhoneUploadCrypto.Open(key, changed, aad));
        Assert.ThrowsAny<CryptographicException>(() =>
            PhoneUploadCrypto.Open(
                key,
                envelope,
                PhoneUploadCrypto.AssociatedData("session", "work2")
            )
        );
        Assert.ThrowsAny<CryptographicException>(() =>
            PhoneUploadCrypto.Open(key, envelope.AsSpan(..20), aad)
        );
    }
}
