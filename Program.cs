using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WmBankingApp.Configuration;
using WmBankingApp.Data;
using WmBankingApp.Models;
using WmBankingApp.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure SQLite Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=wm_banking.db";

builder.Services.AddDbContext<BankingDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Configure ASP.NET Core Identity with Secure Password Policies
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password hashing via PBKDF2; relaxed complexity for demo test credentials (e.g. name123)
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // Account lockout policy against brute force attacks
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<BankingDbContext>()
.AddDefaultTokenProviders();

// 3. Configure Secure Cookie Authentication
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(4);
    options.SlidingExpiration = true;
});

// 4. Register AWS Configuration Options
builder.Services.Configure<AwsSettings>(
    builder.Configuration.GetSection(AwsSettings.SectionName));
builder.Services.Configure<AwsIntegrationOptions>(
    builder.Configuration.GetSection(AwsSettings.SectionName));

// 5. Register AWS Cloud Services with Graceful Fallback
builder.Services.AddSingleton<IS3StorageService, S3StorageService>();
builder.Services.AddSingleton<ISesEmailService, SesEmailService>();
builder.Services.AddSingleton<AiAssistantService>(); // Local deterministic simulation fallback
builder.Services.AddSingleton<IAiAssistantService, BedrockAiAssistantService>(); // Amazon Bedrock Claude 3 engine

// 6. Register Domain Banking & Ticket Services
builder.Services.AddScoped<IBankingService, BankingService>();
builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();

// 7. Register Health Checks for Database Verification
builder.Services.AddHealthChecks()
    .AddDbContextCheck<BankingDbContext>("SQLite-Database");

// 8. Add MVC Controllers and Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed initial database tables and demo accounts
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbInitializer.SeedAsync(services);
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Database seeded successfully with demo banking accounts.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Health Check Endpoints
app.MapHealthChecks("/health/ready");
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
