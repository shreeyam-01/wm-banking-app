namespace WmBankingApp.Configuration;

/// <summary>
/// Configuration model mapped to the AwsSettings section in appsettings.json.
/// </summary>
public class AwsSettings
{
    public const string SectionName = "AwsSettings";

    public string Region { get; set; } = "us-east-1";
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;

    public S3StorageOptions S3 { get; set; } = new();
    public BedrockAiOptions Bedrock { get; set; } = new();
    public SesEmailOptions Ses { get; set; } = new();
}

public class S3StorageOptions
{
    public string BucketName { get; set; } = "wm-banking-kyc-shreeyam";
    public string Region { get; set; } = "ap-southeast-2";
    public bool Enabled { get; set; } = false;
}

public class BedrockAiOptions
{
    public string ModelId { get; set; } = "anthropic.claude-3-haiku-20240307-v1:0";
    public string Region { get; set; } = "us-east-1";
    public bool Enabled { get; set; } = false;
}

public class SesEmailOptions
{
    public string SenderEmail { get; set; } = "notifications@wmbanking.com";
    public string Region { get; set; } = "us-east-1";
    public bool Enabled { get; set; } = false;
}

/// <summary>
/// Alias for backward compatibility with initial phase code.
/// </summary>
public class AwsIntegrationOptions : AwsSettings
{
}
