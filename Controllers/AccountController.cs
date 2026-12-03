using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WmBankingApp.Models;
using WmBankingApp.ViewModels;

namespace WmBankingApp.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Dashboard", "Customer");
        }
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email address already exists.");
            return View(model);
        }

        var randomCustNum = Random.Shared.Next(10000, 99999);
        var randomAccNum = $"{Random.Shared.Next(1000, 9999)}-{Random.Shared.Next(1000, 9999)}-{Random.Shared.Next(1000, 9999)}";

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            CustomerId = $"WM-CUST-{randomCustNum}",
            AccountNumber = randomAccNum,
            Tier = "Standard",
            AccountBalance = 1000.00m, // Opening welcome balance
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        // Secure password hashing with PBKDF2 (ASP.NET Core Identity standard)
        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Customer");
            await _signInManager.SignInAsync(user, isPersistent: false);
            _logger.LogInformation("New user {Email} registered successfully.", model.Email);
            TempData["SuccessMessage"] = $"Welcome to WM Banking, {user.FullName}! Your digital account {user.AccountNumber} has been created.";
            return RedirectToAction("Dashboard", "Customer");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("SupportAgent"))
            {
                return RedirectToAction("Dashboard", "Support");
            }
            return RedirectToAction("Dashboard", "Customer");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid login credentials or account inactive.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            _logger.LogInformation("User {Email} logged in successfully.", model.Email);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            var isAgent = await _userManager.IsInRoleAsync(user, "SupportAgent");
            if (isAgent)
            {
                return RedirectToAction("Dashboard", "Support");
            }

            return RedirectToAction("Dashboard", "Customer");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Account locked due to multiple failed login attempts. Please try again later.");
            return View(model);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    private static readonly HashSet<string> AllowedDemoEmails = new(StringComparer.OrdinalIgnoreCase)
    {
        "shreeyam@wmbanking.com",
        "himal@wmbanking.com",
        "nadi@wmbanking.com",
        "taal@wmbanking.com",
        "shree-support@wmbanking.com"
    };

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickDemoLogin(string? role = null, string? email = null)
    {
        string targetEmail = !string.IsNullOrWhiteSpace(email) && AllowedDemoEmails.Contains(email.Trim())
            ? email.Trim()
            : (string.Equals(role, "agent", StringComparison.OrdinalIgnoreCase)
                ? "shree-support@wmbanking.com"
                : "shreeyam@wmbanking.com");

        var user = await _userManager.FindByEmailAsync(targetEmail);
        if (user != null)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            if (await _userManager.IsInRoleAsync(user, "SupportAgent"))
            {
                TempData["SuccessMessage"] = $"Logged in as Support Agent ({user.FullName}).";
                return RedirectToAction("Dashboard", "Support");
            }

            TempData["SuccessMessage"] = $"Logged in as Customer ({user.FullName} - {user.Tier}).";
            return RedirectToAction("Dashboard", "Customer");
        }

        TempData["ErrorMessage"] = "Demo account could not be found. Please ensure DB is seeded.";
        return RedirectToAction("Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["SuccessMessage"] = "You have been logged out securely.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
