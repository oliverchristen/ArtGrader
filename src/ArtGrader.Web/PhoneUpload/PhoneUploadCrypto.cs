using System.Security.Cryptography;
using System.Text;

namespace ArtGrader.Web.PhoneUpload;

/// <summary>
/// The encryption between the phone page and ArtGrader: ChaCha20-Poly1305 with the key from the QR code. The page comes
/// over plain HTTP; the key is in the part of the link after #, which the browser never sends. So someone who reads
/// along in the WLAN sees neither the photos nor the key. Someone who can change the traffic could change the page
/// itself; the overview for school management says so.
/// An envelope is the 12-byte nonce, then the ciphertext, then the 16-byte tag.
/// </summary>
public static class PhoneUploadCrypto
{
    public const int KeySize = 32;
    public const int NonceSize = 12;
    public const int TagSize = 16;

    public static byte[] Open(
        ReadOnlySpan<byte> key,
        ReadOnlySpan<byte> envelope,
        ReadOnlySpan<byte> associatedData
    )
    {
        if (envelope.Length < NonceSize + TagSize)
        {
            throw new AuthenticationTagMismatchException();
        }
        var nonce = envelope[..NonceSize];
        var ciphertext = envelope[NonceSize..^TagSize];
        var tag = envelope[^TagSize..];
        var plaintext = new byte[ciphertext.Length];
        using var cipher = new ChaCha20Poly1305(key);
        cipher.Decrypt(nonce, ciphertext, tag, plaintext, associatedData);
        return plaintext;
    }

    public static byte[] Seal(
        ReadOnlySpan<byte> key,
        ReadOnlySpan<byte> nonce,
        ReadOnlySpan<byte> plaintext,
        ReadOnlySpan<byte> associatedData
    )
    {
        var envelope = new byte[NonceSize + plaintext.Length + TagSize];
        nonce.CopyTo(envelope);
        using var cipher = new ChaCha20Poly1305(key);
        cipher.Encrypt(
            nonce,
            plaintext,
            envelope.AsSpan(NonceSize, plaintext.Length),
            envelope.AsSpan(^TagSize),
            associatedData
        );
        return envelope;
    }

    /// <summary>Binds a photo to its session and its work, so that it cannot be moved to another one.</summary>
    public static byte[] AssociatedData(string sessionId, string work) =>
        Encoding.UTF8.GetBytes($"artgrader-phone-v1|{sessionId}|{work}");
}
