using WmBankingApp.Models;
using WmBankingApp.Services;

namespace WmBankingApp.ViewModels;

public class SupportDashboardViewModel
{
    public SupportDashboardMetrics Metrics { get; set; } = new();
    public List<SupportTicket> RecentTickets { get; set; } = new();
    public List<SupportTicket> CriticalAlertTickets { get; set; } = new();
}

public class CustomerKycDocumentView
{
    public KycDocument Document { get; set; } = null!;
    public string? PresignedUrl { get; set; }
}

public class TicketDetailViewModel
{
    public SupportTicket? Ticket { get; set; }
    public AiAnalysisResult? AiAnalysis { get; set; }
    public List<CustomerKycDocumentView> CustomerKycDocuments { get; set; } = new();
    public List<ProductApplication> CustomerApplications { get; set; } = new();
}

public class AiAssistantPlaygroundViewModel
{
    public string SampleScenario { get; set; } = string.Empty;
    public string CustomerQuery { get; set; } = string.Empty;
    public AiAnalysisResult? Result { get; set; }
}
