using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WmBankingApp.Models;
using WmBankingApp.Services;
using WmBankingApp.ViewModels;

namespace WmBankingApp.Controllers;

[Authorize]
public class CustomerController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBankingService _bankingService;
    private readonly IS3StorageService _s3StorageService;
    private readonly ISupportTicketService _ticketService;
    private readonly IAiAssistantService _aiService;
    private readonly ILogger<CustomerController> _logger;

    public CustomerController(
        UserManager<ApplicationUser> userManager,
        IBankingService bankingService,
        IS3StorageService s3StorageService,
        ISupportTicketService ticketService,
        IAiAssistantService aiService,
        ILogger<CustomerController> logger)
    {
        _userManager = userManager;
        _bankingService = bankingService;
        _s3StorageService = s3StorageService;
        _ticketService = ticketService;
        _aiService = aiService;
        _logger = logger;
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        return await _userManager.GetUserAsync(User);
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var applications = await _bankingService.GetUserApplicationsAsync(user.Id);
        var kycDocs = await _bankingService.GetUserKycDocumentsAsync(user.Id);
        var notifications = await _bankingService.GetUserNotificationsAsync(user.Id);
        var products = await _bankingService.GetActiveProductsAsync();
        var transactions = await _bankingService.GetCustomerTransactionsAsync(user.AccountNumber);

        var viewModel = new CustomerDashboardViewModel
        {
            Customer = user,
            RecentApplications = applications.Take(3).ToList(),
            KycDocuments = kycDocs,
            Notifications = notifications,
            RecommendedProducts = products.Take(3).ToList(),
            RecentTransactions = transactions.Take(4).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var model = new CustomerProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            CustomerId = user.CustomerId,
            AccountNumber = user.AccountNumber,
            Tier = user.Tier,
            AccountBalance = user.AccountBalance,
            MemberSince = user.CreatedAt,
            TwoFactorEnabled = user.TwoFactorEnabled,
            Address = "742 Evergreen Terrace, Seattle, WA 98101"
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(CustomerProfileViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        if (string.IsNullOrWhiteSpace(model.FullName))
        {
            ModelState.AddModelError(nameof(model.FullName), "Full name is required.");
            return View("Profile", model);
        }

        user.FullName = model.FullName;
        user.PhoneNumber = model.PhoneNumber;
        await _userManager.UpdateAsync(user);

        TempData["SuccessMessage"] = "Your profile information has been updated successfully.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Products()
    {
        var products = await _bankingService.GetActiveProductsAsync();
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> Apply(int? id)
    {
        if (!id.HasValue)
        {
            return RedirectToAction(nameof(Products));
        }

        var product = await _bankingService.GetProductByIdAsync(id.Value);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Selected banking product was not found.";
            return RedirectToAction(nameof(Products));
        }

        var model = new ApplyProductViewModel
        {
            ProductId = product.Id,
            Product = product,
            RequestedAmount = product.MinimumDeposit > 0 ? product.MinimumDeposit : 5000.00m,
            EmploymentStatus = "Employed",
            AnnualIncome = 85000.00m
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyProductViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var product = await _bankingService.GetProductByIdAsync(model.ProductId);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Selected banking product was not found.";
            return RedirectToAction(nameof(Products));
        }

        model.Product = product;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var application = new ProductApplication
        {
            UserId = user.Id,
            BankingProductId = model.ProductId,
            RequestedAmount = model.RequestedAmount,
            EmploymentStatus = model.EmploymentStatus,
            AnnualIncome = model.AnnualIncome,
            Purpose = model.Purpose
        };

        var created = await _bankingService.SubmitApplicationAsync(application);

        var ticketCategory = product.Category == ProductCategory.CreditCard
            ? TicketCategory.CardServices
            : TicketCategory.LoanApplication;

        await CreateCustomerTicketWithAiAsync(
            user,
            subject: $"Product Application: {product.Name} ({created.ApplicationNumber})",
            description: $"Customer {user.FullName} submitted application {created.ApplicationNumber} for {product.Name} requesting {created.RequestedAmount:C}. Employment: {created.EmploymentStatus} (Annual Income: {created.AnnualIncome:C}). Purpose: {created.Purpose}",
            category: ticketCategory,
            priority: TicketPriority.Medium);

        TempData["SuccessMessage"] = $"Your application {created.ApplicationNumber} for '{product.Name}' has been submitted successfully!";
        return RedirectToAction(nameof(Applications));
    }

    [HttpGet]
    public async Task<IActionResult> Applications()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var applications = await _bankingService.GetUserApplicationsAsync(user.Id);
        return View(applications);
    }

    [HttpGet]
    public async Task<IActionResult> Kyc()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var kycDocs = await _bankingService.GetUserKycDocumentsAsync(user.Id);
        ViewBag.Documents = kycDocs;
        return View(new KycUploadViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadKyc(KycUploadViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        if (model.File == null || model.File.Length == 0)
        {
            ModelState.AddModelError(nameof(model.File), "Please select a valid identity verification document.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Documents = await _bankingService.GetUserKycDocumentsAsync(user.Id);
            return View("Kyc", model);
        }

        var document = new KycDocument
        {
            UserId = user.Id,
            DocumentType = model.DocumentType,
            DocumentNumber = model.DocumentNumber,
            FileName = Path.GetFileName(model.File!.FileName),
            ContentType = model.File.ContentType,
            FileSizeBytes = model.File.Length,
            Status = KycStatus.UnderVerification
        };

        using (var stream = model.File.OpenReadStream())
        {
            await _bankingService.RegisterKycDocumentAsync(document, stream);
        }

        await CreateCustomerTicketWithAiAsync(
            user,
            subject: $"KYC Document Verification: {document.DocumentType} ({document.FileName})",
            description: $"Customer {user.FullName} uploaded {document.DocumentType} (Document #: {document.DocumentNumber}, File: {document.FileName}) to encrypted storage ({document.S3BucketName}) for compliance verification.",
            category: TicketCategory.KycCompliance,
            priority: TicketPriority.Medium);

        var storageLocation = _s3StorageService.IsEnabled ? $"Amazon S3 vault ({document.S3BucketName})" : "Encrypted local vault";
        TempData["SuccessMessage"] = $"Document '{document.FileName}' submitted successfully and uploaded to {storageLocation}.";
        return RedirectToAction(nameof(Kyc));
    }

    [HttpGet]
    public async Task<IActionResult> DownloadKycFile(string key)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var kycDocs = await _bankingService.GetUserKycDocumentsAsync(user.Id);
        var doc = kycDocs.FirstOrDefault(d => d.S3ObjectKey == key);

        bool isAgent = User.IsInRole("SupportAgent") || User.IsInRole("Administrator");
        if (doc == null && !isAgent)
        {
            return NotFound("KYC document not found or access unauthorized.");
        }

        var bucket = doc?.S3BucketName ?? _s3StorageService.BucketName;
        var (stream, contentType) = await _s3StorageService.DownloadFileAsync(key, bucket);

        if (stream == null)
        {
            return NotFound("The requested document could not be retrieved from storage.");
        }

        var downloadName = Path.GetFileName(key);
        return File(stream, contentType ?? "application/octet-stream", downloadName);
    }

    [HttpGet]
    public async Task<IActionResult> Notifications()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var notifications = await _bankingService.GetUserNotificationsAsync(user.Id);
        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkNotificationRead(int id)
    {
        var user = await GetCurrentUserAsync();
        if (user != null)
        {
            await _bankingService.MarkNotificationAsReadAsync(id, user.Id);
        }
        return RedirectToAction(nameof(Notifications));
    }

    [HttpGet]
    public async Task<IActionResult> Transfer()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var model = new TransferViewModel
        {
            SenderAccountNumber = user.AccountNumber,
            AvailableBalance = user.AccountBalance
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Transfer(TransferViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        model.SenderAccountNumber = user.AccountNumber;
        model.AvailableBalance = user.AccountBalance;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _bankingService.ExecuteTransferAsync(
            user, model.RecipientAccountNumber, model.Amount, model.Description);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Transfer of ${model.Amount:N2} to {model.RecipientAccountNumber} completed successfully! (Ref: {result.Reference})";
        return RedirectToAction(nameof(Transactions));
    }

    [HttpGet]
    public async Task<IActionResult> Transactions()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var transactions = await _bankingService.GetCustomerTransactionsAsync(user.AccountNumber);

        var model = new CustomerTransactionsViewModel
        {
            AccountNumber = user.AccountNumber,
            CurrentBalance = user.AccountBalance,
            Transactions = transactions
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Support()
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        var myTickets = await _ticketService.GetTicketsByCustomerAsync(user.CustomerId, user.Email);
        var model = new CustomerSupportViewModel
        {
            MyTickets = myTickets
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Support(CustomerSupportViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            model.MyTickets = await _ticketService.GetTicketsByCustomerAsync(user.CustomerId, user.Email);
            return View(model);
        }

        var createdTicket = await CreateCustomerTicketWithAiAsync(
            user,
            subject: model.Subject,
            description: model.Description,
            category: model.Category,
            priority: model.Priority);

        TempData["SuccessMessage"] = $"Support ticket {createdTicket.TicketNumber} submitted successfully. Our SHREE-SUPPORT team will review it shortly.";
        return RedirectToAction(nameof(Support));
    }

    private async Task<SupportTicket> CreateCustomerTicketWithAiAsync(
        ApplicationUser user,
        string subject,
        string description,
        TicketCategory category,
        TicketPriority priority)
    {
        var ticket = new SupportTicket
        {
            CustomerId = user.CustomerId,
            CustomerName = user.FullName,
            CustomerEmail = user.Email ?? string.Empty,
            CustomerTier = user.Tier,
            Subject = subject,
            Description = description,
            Category = category,
            Priority = priority,
            Status = TicketStatus.Open,
            AssignedAgentName = "SHREE-SUPPORT"
        };

        try
        {
            var aiResult = await _aiService.AnalyzeTicketAsync(ticket);
            ticket.AiInsight = new TicketAiInsight
            {
                Summary = aiResult.Summary,
                Sentiment = aiResult.Sentiment,
                SentimentScore = aiResult.SentimentScore,
                SuggestedResponse = aiResult.SuggestedResponse,
                NextBestAction = aiResult.NextBestAction,
                ConfidenceScore = aiResult.ConfidenceScore,
                ModelUsed = aiResult.ModelEngine,
                AnalyzedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SHREEAI pre-analysis failed during ticket creation; proceeding without pre-computed insight.");
        }

        return await _ticketService.CreateTicketAsync(ticket);
    }
}
