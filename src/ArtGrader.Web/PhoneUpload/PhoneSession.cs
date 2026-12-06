using System.Buffers.Text;
using System.Security.Cryptography;
using ArtGrader.Core.Domain;

namespace ArtGrader.Web.PhoneUpload;

public enum PhonePhotoStatus
{
    Accepted,
    Ended,
    InvalidWork,
    Rejected,
    Replayed,
    Full,
}

public sealed record PhonePhoto(PhonePhotoStatus Status, byte[]? Jpeg = null);

/// <summary>Where the photos of a phone session go.</summary>
public enum PhoneTarget
{
    Works,
    Task,
    Lesson,
    Rubric,
    ClassList,
}

public static class PhoneTargets
{
    /// <summary>The document the photos become the pages of, or null for works and the class list.</summary>
    public static DocumentKind? DocumentOf(PhoneTarget target) =>
        target switch
        {
            PhoneTarget.Task => DocumentKind.Task,
            PhoneTarget.Lesson => DocumentKind.Lesson,
            PhoneTarget.Rubric => DocumentKind.Rubric,
            _ => null,
        };
}

/// <summary>
/// One connection to a phone: it adds photos to one assignment until the teacher ends it or nothing arrives for
/// <see cref="IdleLimit"/>. Only who has the key from the QR code can add photos, and nobody can read anything.
/// </summary>
public sealed class PhoneSession
{
    public const int MaxPhotos = 200;
    public static readonly TimeSpan IdleLimit = TimeSpan.FromMinutes(30);

    private readonly byte[] key;
    private readonly Lock gate = new();
    private readonly HashSet<string> seenNonces = [];
    private readonly Dictionary<string, Guid> works = [];
    private DateTimeOffset lastActivity;
    private bool ended;
    private int photoCount;

    public PhoneSession(Guid examId, DateTimeOffset now)
        : this(
            examId,
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(16)),
            RandomNumberGenerator.GetBytes(PhoneUploadCrypto.KeySize),
            now
        ) { }

    public PhoneSession(Guid examId, string id, byte[] key, DateTimeOffset now)
    {
        ExamId = examId;
        Id = id;
        this.key = key;
        lastActivity = now;
    }

    public string Id { get; }

    public PhoneTarget Target { get; init; } = PhoneTarget.Works;

    /// <summary>True for the first photo of a document: it replaces what was uploaded before, the next ones add pages.</summary>
    public bool StartsDocument()
    {
        lock (gate)
        {
            if (documentStarted)
            {
                return false;
            }
            documentStarted = true;
            return true;
        }
    }

    private bool documentStarted;

    public Guid ExamId { get; }

    public int PhotoCount => Volatile.Read(ref photoCount);

    /// <summary>Serializes the uploads of one phone, so that the photos of one work end up in one work.</summary>
    public SemaphoreSlim Uploads { get; } = new(1, 1);

    /// <summary>The address the QR code shows. The key follows the #, so the phone never sends it.</summary>
    public string Link(string baseUrl) =>
        $"{baseUrl.TrimEnd('/')}/m/{Id}#k={Base64Url.EncodeToString(key)}";

    public bool IsEnded(DateTimeOffset now)
    {
        lock (gate)
        {
            return ended || now - lastActivity >= IdleLimit;
        }
    }

    public void End()
    {
        lock (gate)
        {
            ended = true;
        }
    }

    public static bool IsValidWork(string? work) =>
        work is { Length: >= 8 and <= 32 }
        && work.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9');

    /// <summary>Decrypts one photo. Each envelope is accepted once only, so a recorded upload cannot be sent again.</summary>
    public PhonePhoto Open(string work, ReadOnlySpan<byte> envelope, DateTimeOffset now)
    {
        if (IsEnded(now))
        {
            return new PhonePhoto(PhonePhotoStatus.Ended);
        }
        if (!IsValidWork(work))
        {
            return new PhonePhoto(PhonePhotoStatus.InvalidWork);
        }
        if (PhotoCount >= MaxPhotos)
        {
            return new PhonePhoto(PhonePhotoStatus.Full);
        }
        byte[] jpeg;
        try
        {
            jpeg = PhoneUploadCrypto.Open(
                key,
                envelope,
                PhoneUploadCrypto.AssociatedData(Id, work)
            );
        }
        catch (CryptographicException)
        {
            return new PhonePhoto(PhonePhotoStatus.Rejected);
        }
        lock (gate)
        {
            if (!seenNonces.Add(Convert.ToHexString(envelope[..PhoneUploadCrypto.NonceSize])))
            {
                return new PhonePhoto(PhonePhotoStatus.Replayed);
            }
            lastActivity = now;
        }
        return new PhonePhoto(PhonePhotoStatus.Accepted, jpeg);
    }

    /// <summary>The work that earlier photos of the same work on the phone went into.</summary>
    public Guid? SubmissionOf(string work)
    {
        lock (gate)
        {
            return works.TryGetValue(work, out var id) ? id : null;
        }
    }

    public void Added(string work, Guid submissionId, DateTimeOffset now)
    {
        lock (gate)
        {
            works[work] = submissionId;
            lastActivity = now;
        }
        Interlocked.Increment(ref photoCount);
    }

    /// <summary>The work was deleted on the computer: the next photo of it starts a new work.</summary>
    public void Forget(string work)
    {
        lock (gate)
        {
            works.Remove(work);
        }
    }
}
