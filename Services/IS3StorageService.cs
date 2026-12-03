namespace WmBankingApp.Services;

public interface IS3StorageService
{
    bool IsEnabled { get; }
    string BucketName { get; }

    /// <summary>
    /// Uploads a file to Amazon S3 (or falls back to local storage if S3 is disabled or unavailable).
    /// </summary>
    Task<(bool Success, string ObjectKey, string BucketName, string? ErrorMessage)> UploadFileAsync(
        Stream fileStream, string fileName, string contentType, string userId);

    /// <summary>
    /// Generates a presigned URL (15-minute expiration by default) for secure document download/viewing.
    /// </summary>
    Task<string?> GeneratePresignedUrlAsync(string objectKey, string bucketName, int expirationMinutes = 15);

    /// <summary>
    /// Downloads a file stream from S3 or local storage fallback.
    /// </summary>
    Task<(Stream? Stream, string? ContentType)> DownloadFileAsync(string objectKey, string bucketName);
}
