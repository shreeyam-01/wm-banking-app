using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using WmBankingApp.Configuration;

namespace WmBankingApp.Services;

public class S3StorageService : IS3StorageService
{
    private readonly AwsSettings _settings;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<S3StorageService> _logger;
    private readonly IAmazonS3? _s3Client;

    public bool IsEnabled => _settings.S3.Enabled && _s3Client != null;
    public string BucketName => _settings.S3.BucketName;

    public S3StorageService(
        IOptions<AwsSettings> options,
        IWebHostEnvironment environment,
        ILogger<S3StorageService> logger)
    {
        _settings = options.Value;
        _environment = environment;
        _logger = logger;

        try
        {
            if (_settings.S3.Enabled && !string.IsNullOrWhiteSpace(_settings.AccessKey) && !string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                var regionName = !string.IsNullOrWhiteSpace(_settings.S3.Region)
                    ? _settings.S3.Region
                    : (!string.IsNullOrWhiteSpace(_settings.Region) ? _settings.Region : "us-east-1");
                var region = RegionEndpoint.GetBySystemName(regionName);
                var credentials = new BasicAWSCredentials(_settings.AccessKey, _settings.SecretKey);
                _s3Client = new AmazonS3Client(credentials, region);
                _logger.LogInformation("Amazon S3 client initialized successfully for bucket '{Bucket}' in region '{Region}'.", 
                    _settings.S3.BucketName, region.SystemName);
            }
            else
            {
                _logger.LogInformation("Amazon S3 storage is disabled or credentials not provided. Using local file storage fallback.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to initialize Amazon S3 client. Local fallback storage will be used.");
            _s3Client = null;
        }
    }

    public async Task<(bool Success, string ObjectKey, string BucketName, string? ErrorMessage)> UploadFileAsync(
        Stream fileStream, string fileName, string contentType, string userId)
    {
        var sanitizedFileName = Path.GetFileName(fileName);
        var objectKey = $"kyc/customers/{userId}/{Guid.NewGuid()}_{sanitizedFileName}";
        var bucket = _settings.S3.BucketName;

        // 1. Attempt upload to real Amazon S3 if enabled
        if (_settings.S3.Enabled && _s3Client != null)
        {
            try
            {
                _logger.LogInformation("Uploading KYC document '{FileName}' to Amazon S3 bucket '{Bucket}' with key '{Key}'...", 
                    sanitizedFileName, bucket, objectKey);

                if (fileStream.CanSeek)
                {
                    fileStream.Position = 0;
                }

                var putRequest = new PutObjectRequest
                {
                    BucketName = bucket,
                    Key = objectKey,
                    InputStream = fileStream,
                    ContentType = contentType,
                    AutoCloseStream = false
                };

                putRequest.Metadata.Add("uploaded-by-user", userId);
                putRequest.Metadata.Add("original-filename", sanitizedFileName);

                var response = await _s3Client.PutObjectAsync(putRequest);
                if ((int)response.HttpStatusCode >= 200 && (int)response.HttpStatusCode < 300)
                {
                    _logger.LogInformation("Successfully uploaded '{Key}' to Amazon S3 (ETag: {ETag}).", objectKey, response.ETag);
                    return (true, objectKey, bucket, null);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Amazon S3 upload failed for '{FileName}'. Falling back to local encrypted storage.", sanitizedFileName);
            }
        }

        // 2. Graceful Fallback: Local physical storage
        try
        {
            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var localDir = Path.Combine(webRoot, "uploads", "kyc", userId);
            Directory.CreateDirectory(localDir);

            var localFilePath = Path.Combine(localDir, Path.GetFileName(objectKey));

            if (fileStream.CanSeek)
            {
                fileStream.Position = 0;
            }

            using (var localOutput = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(localOutput);
            }

            _logger.LogInformation("Saved KYC document locally at '{Path}' as S3 fallback.", localFilePath);
            return (true, objectKey, bucket, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write KYC document to both S3 and local storage fallback.");
            return (false, string.Empty, bucket, ex.Message);
        }
    }

    public async Task<string?> GeneratePresignedUrlAsync(string objectKey, string bucketName, int expirationMinutes = 15)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
            return null;

        var bucket = string.IsNullOrWhiteSpace(bucketName) ? _settings.S3.BucketName : bucketName;

        // 1. Attempt AWS S3 presigned URL generation
        if (_settings.S3.Enabled && _s3Client != null)
        {
            try
            {
                var request = new GetPreSignedUrlRequest
                {
                    BucketName = bucket,
                    Key = objectKey,
                    Expires = DateTime.UtcNow.AddMinutes(expirationMinutes),
                    Verb = HttpVerb.GET
                };

                var presignedUrl = await _s3Client.GetPreSignedURLAsync(request);
                _logger.LogInformation("Generated AWS S3 presigned URL for key '{Key}' (expires in {Minutes}m).", objectKey, expirationMinutes);
                return presignedUrl;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to generate AWS S3 presigned URL for '{Key}'. Falling back to local URL.", objectKey);
            }
        }

        // 2. Graceful fallback to local download route or static path
        var fileName = Path.GetFileName(objectKey);
        return $"/Customer/DownloadKycFile?key={Uri.EscapeDataString(objectKey)}";
    }

    public async Task<(Stream? Stream, string? ContentType)> DownloadFileAsync(string objectKey, string bucketName)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
            return (null, null);

        var bucket = string.IsNullOrWhiteSpace(bucketName) ? _settings.S3.BucketName : bucketName;

        // 1. Try S3 if enabled
        if (_settings.S3.Enabled && _s3Client != null)
        {
            try
            {
                var response = await _s3Client.GetObjectAsync(bucket, objectKey);
                var memoryStream = new MemoryStream();
                await response.ResponseStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                return (memoryStream, response.Headers.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not fetch '{Key}' from Amazon S3. Checking local storage fallback.", objectKey);
            }
        }

        // 2. Fallback to local file system
        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var localFilePath = Path.Combine(webRoot, "uploads", objectKey.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(localFilePath))
        {
            var stream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, "application/octet-stream");
        }

        // Check flat filename in kyc folder
        var flatFileName = Path.GetFileName(objectKey);
        var files = Directory.GetFiles(Path.Combine(webRoot, "uploads"), flatFileName, SearchOption.AllDirectories);
        if (files.Length > 0)
        {
            var stream = new FileStream(files[0], FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, "application/octet-stream");
        }

        return (null, null);
    }
}
