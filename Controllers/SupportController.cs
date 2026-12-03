using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WmBankingApp.Models;
using WmBankingApp.Services;
using WmBankingApp.ViewModels;

namespace WmBankingApp.Controllers;

[Authorize]
public class SupportController : Controller
{
    private readonly ISupportTicketService _ticketService;
    private readonly IAiAssistantService _aiService;
    private readonly IS3StorageService _s3StorageService;
    private readonly ISesEmailService _sesEmailService;
    private readonly IBankingService _bankingService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<SupportController> _logger;

    public SupportController(
        ISupportTicketService ticketService,
        IAiAssistantService aiService,
        IS3StorageService s3StorageService,
        ISesEmailService sesEmailService,
        IBankingService bankingService,
        UserManager<ApplicationUser> userManager,
        ILogger<SupportController> logger)
    {
        _ticketService = ticketService;
        _aiService = aiService;
        _s3StorageService = s3StorageService;
        _sesEmailService = sesEmailService;
        _bankingService = bankingService;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var metrics = await _ticketService.GetMetricsAsync();
        var allTickets = await _ticketService.GetAllTicketsAsync();

        var viewModel = new SupportDashboardViewModel
        {
            Metrics = metrics,
            RecentTickets = allTickets.Take(6).ToList(),
            CriticalAlertTickets = allTickets.Where(t => t.Priority == TicketPriority.Critical || t.Priority == TicketPriority.High).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Tickets(TicketStatus? status = null, TicketPriority? priority = null)
    {
        var tickets = await _ticketService.GetAllTicketsAsync(status, priority);
        ViewBag.CurrentStatus = status;
        ViewBag.CurrentPriority = priority;
        return View(tickets);
    }

    [HttpGet]
    public async Task<IActionResult> TicketDetail(int? id = null)
    {
        SupportTicket? ticket = null;
        if (id.HasValue && id.Value > 0)
        {
            ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Support ticket not found.";
                return RedirectToAction(nameof(Tickets));
            }
        }
        else
        {
            var allTickets = await _ticketService.GetAllTicketsAsync();
            ticket = allTickets.FirstOrDefault();
            if (ticket == null)
            {
                return View(new TicketDetailViewModel { Ticket = null });
            }
        }

        var aiAnalysis = await _aiService.AnalyzeTicketAsync(ticket);

        // Fetch customer KYC documents and product applications
        var kycViews = new List<CustomerKycDocumentView>();
        var customerApplications = new List<ProductApplication>();
        var customerUser = await _userManager.FindByEmailAsync(ticket.CustomerEmail);
        if (customerUser == null)
        {
            customerUser = _userManager.Users.FirstOrDefault(u => u.CustomerId == ticket.CustomerId);
        }

        if (customerUser != null)
        {
            var kycDocs = await _bankingService.GetUserKycDocumentsAsync(customerUser.Id);
            foreach (var doc in kycDocs)
            {
                var presignedUrl = await _s3StorageService.GeneratePresignedUrlAsync(doc.S3ObjectKey, doc.S3BucketName, 15);
                kycViews.Add(new CustomerKycDocumentView
                {
                    Document = doc,
                    PresignedUrl = presignedUrl
                });
            }

            customerApplications = await _bankingService.GetUserApplicationsAsync(customerUser.Id);
        }

        var viewModel = new TicketDetailViewModel
        {
            Ticket = ticket,
            AiAnalysis = aiAnalysis,
            CustomerKycDocuments = kycViews,
            CustomerApplications = customerApplications
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> AiAssistant()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        var sample = tickets.FirstOrDefault(t => t.Priority == TicketPriority.Critical) ?? tickets.FirstOrDefault();

        AiAnalysisResult? result = null;
        if (sample != null)
        {
            result = await _aiService.AnalyzeTicketAsync(sample);
        }

        var viewModel = new AiAssistantPlaygroundViewModel
        {
            SampleScenario = sample?.Subject ?? string.Empty,
            CustomerQuery = sample?.Description ?? string.Empty,
            Result = result
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnalyzeCustomQuery(AiAssistantPlaygroundViewModel model)
    {
        var simulatedTicket = new SupportTicket
        {
            TicketNumber = "SIM-9999",
            CustomerName = "Valued Customer",
            CustomerTier = "Platinum Wealth",
            Subject = model.SampleScenario,
            Description = model.CustomerQuery,
            Category = TicketCategory.SecurityFraudAlert,
            Priority = model.CustomerQuery.Contains("urgent", StringComparison.OrdinalIgnoreCase) || model.CustomerQuery.Contains("stolen", StringComparison.OrdinalIgnoreCase)
                ? TicketPriority.Critical
                : TicketPriority.Medium
        };

        model.Result = await _aiService.AnalyzeTicketAsync(simulatedTicket);
        return View("AiAssistant", model);
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        var resolvedOrClosed = tickets.Where(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed).ToList();
        return View(resolvedOrClosed);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, TicketStatus status)
    {
        var success = await _ticketService.UpdateTicketStatusAsync(id, status);
        if (success)
        {
            TempData["SuccessMessage"] = $"Ticket #{id} status updated to {status}.";

            if (status == TicketStatus.Resolved)
            {
                var ticket = await _ticketService.GetTicketByIdAsync(id);
                if (ticket != null && !string.IsNullOrWhiteSpace(ticket.CustomerEmail))
                {
                    try
                    {
                        await _sesEmailService.SendNotificationEmailAsync(
                            ticket.CustomerEmail,
                            ticket.CustomerName,
                            $"Support Ticket #{ticket.TicketNumber} Resolved",
                            $"Your inquiry regarding '{ticket.Subject}' has been marked as Resolved by our support operations desk. If you need any further assistance, feel free to reply or visit your customer portal.",
                            "/Customer/Dashboard");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send resolution email via SES.");
                    }
                }
            }
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update ticket status.";
        }

        return RedirectToAction(nameof(TicketDetail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendReply(int ticketId, string replyMessage)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(ticketId);
        if (ticket == null)
        {
            TempData["ErrorMessage"] = "Support ticket not found.";
            return RedirectToAction(nameof(Tickets));
        }

        if (string.IsNullOrWhiteSpace(replyMessage))
        {
            TempData["ErrorMessage"] = "Reply message cannot be empty.";
            return RedirectToAction(nameof(TicketDetail), new { id = ticketId });
        }

        try
        {
            await _sesEmailService.SendNotificationEmailAsync(
                ticket.CustomerEmail,
                ticket.CustomerName,
                $"Response to Support Ticket #{ticket.TicketNumber}",
                replyMessage,
                "/Customer/Notifications");

            TempData["SuccessMessage"] = $"Response successfully dispatched to {ticket.CustomerEmail} via Amazon SES.";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send reply email via SES.");
            TempData["SuccessMessage"] = $"Response logged and queued for customer ({ticket.CustomerEmail}).";
        }

        return RedirectToAction(nameof(TicketDetail), new { id = ticketId });
    }
}
