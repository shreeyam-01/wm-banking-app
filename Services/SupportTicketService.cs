using Microsoft.EntityFrameworkCore;
using WmBankingApp.Data;
using WmBankingApp.Models;

namespace WmBankingApp.Services;

public class SupportTicketService : ISupportTicketService
{
    private readonly BankingDbContext _context;

    public SupportTicketService(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<List<SupportTicket>> GetAllTicketsAsync(TicketStatus? statusFilter = null, TicketPriority? priorityFilter = null)
    {
        var query = _context.SupportTickets
            .Include(t => t.AiInsight)
            .AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(t => t.Status == statusFilter.Value);
        }

        if (priorityFilter.HasValue)
        {
            query = query.Where(t => t.Priority == priorityFilter.Value);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<List<SupportTicket>> GetTicketsByCustomerAsync(string customerId, string? customerEmail = null)
    {
        return await _context.SupportTickets
            .Include(t => t.AiInsight)
            .Where(t => t.CustomerId == customerId || (!string.IsNullOrEmpty(customerEmail) && t.CustomerEmail == customerEmail))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<SupportTicket?> GetTicketByIdAsync(int id)
    {
        return await _context.SupportTickets
            .Include(t => t.AiInsight)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<SupportTicket?> GetTicketByNumberAsync(string ticketNumber)
    {
        return await _context.SupportTickets
            .Include(t => t.AiInsight)
            .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber);
    }

    public async Task<SupportDashboardMetrics> GetMetricsAsync()
    {
        var tickets = await _context.SupportTickets
            .Include(t => t.AiInsight)
            .ToListAsync();

        var metrics = new SupportDashboardMetrics
        {
            TotalTickets = tickets.Count,
            OpenTickets = tickets.Count(t => t.Status == TicketStatus.Open),
            InProgressTickets = tickets.Count(t => t.Status == TicketStatus.InProgress),
            ResolvedTickets = tickets.Count(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed),
            CriticalPriorityCount = tickets.Count(t => t.Priority == TicketPriority.Critical),
            HighPriorityCount = tickets.Count(t => t.Priority == TicketPriority.High),
            AverageSentimentScore = tickets.Any(t => t.AiInsight != null)
                ? tickets.Where(t => t.AiInsight != null).Select(t => (double)t.AiInsight!.SentimentScore).Average()
                : 0,
            AiConfidenceAverage = tickets.Any(t => t.AiInsight != null)
                ? tickets.Where(t => t.AiInsight != null).Select(t => t.AiInsight!.ConfidenceScore).Average()
                : 0
        };

        return metrics;
    }

    public async Task<SupportTicket> CreateTicketAsync(SupportTicket ticket)
    {
        ticket.TicketNumber = $"TCK-{Random.Shared.Next(1000, 9999)}";
        ticket.CreatedAt = DateTime.UtcNow;
        _context.SupportTickets.Add(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }

    public async Task<bool> UpdateTicketStatusAsync(int id, TicketStatus status)
    {
        var ticket = await _context.SupportTickets.FindAsync(id);
        if (ticket == null) return false;

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}
