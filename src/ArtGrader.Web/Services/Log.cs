namespace ArtGrader.Web.Services;

/// <summary>
/// The log messages with arguments at the levels that are often off. The generated methods build no argument array
/// when the level is off.
/// </summary>
internal static partial class Log
{
    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "ArtGrader is running on {Url}. Data: {Data}"
    )]
    public static partial void Running(this ILogger logger, string url, string data);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Bound the keys to the user account and removed {Count} unprotected key file(s)."
    )]
    public static partial void KeysBound(this ILogger logger, int count);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "The phone upload is open on port {Port}."
    )]
    public static partial void PhoneUploadOpen(this ILogger logger, int? port);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Graded submission {SubmissionId} with {Model}: input {Input}, output {Output}, cache read {CacheRead}, cache write {CacheWrite}"
    )]
    public static partial void Graded(
        this ILogger logger,
        Guid submissionId,
        string model,
        long input,
        long output,
        long cacheRead,
        long cacheWrite
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Mac set-up: link in /Applications {Linked}, Dock entry added {Docked}."
    )]
    public static partial void MacSetUp(this ILogger logger, bool linked, bool docked);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "No ArtGrader window has been open for {Minutes} minutes. ArtGrader is shutting down."
    )]
    public static partial void ShuttingDownIdle(this ILogger logger, double minutes);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Could not check for a new ArtGrader version: {Reason}"
    )]
    public static partial void UpdateCheckFailed(this ILogger logger, string reason);

    [LoggerMessage(Level = LogLevel.Information, Message = "ArtGrader {Version} is available.")]
    public static partial void UpdateAvailable(this ILogger logger, Version version);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Installing ArtGrader {Version} and restarting."
    )]
    public static partial void Installing(this ILogger logger, Version version);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Could not delete {Folder}.")]
    public static partial void CouldNotDelete(
        this ILogger logger,
        Exception exception,
        string folder
    );
}
