using WmBankingApp.Models;

namespace WmBankingApp.Services;

public class SupportDashboardMetrics
{
    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ResolvedTickets { get; set; }
    public int CriticalPriorityCount { get; set; }
    public int HighPriorityCount { get; set; }
    public double AverageSentimentScore { get; set; }
    public double AiConfidenceAverage { get; set; }
}

public interface ISupportTicketService
{
    Task<List<SupportTicket>> GetAllTicketsAsync(TicketStatus? statusFilter = null, TicketPriority? priorityFilter = null);
    Task<List<SupportTicket>> GetTicketsByCustomerAsync(string customerId, string? customerEmail = null);
    Task<SupportTicket?> GetTicketByIdAsync(int id);
    Task<SupportTicket?> GetTicketByNumberAsync(string ticketNumber);
    Task<SupportDashboardMetrics> GetMetricsAsync();
    Task<SupportTicket> CreateTicketAsync(SupportTicket ticket);
    Task<bool> UpdateTicketStatusAsync(int id, TicketStatus status);
}
