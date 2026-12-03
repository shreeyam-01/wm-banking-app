using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WmBankingApp.Models;

namespace WmBankingApp.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<BankingDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Ensure Transactions table exists in SQLite schema
        await context.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""Transactions"" (
                ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Transactions"" PRIMARY KEY AUTOINCREMENT,
                ""FromAccountNumber"" TEXT NOT NULL,
                ""ToAccountNumber"" TEXT NOT NULL,
                ""Amount"" TEXT NOT NULL,
                ""TransactionType"" INTEGER NOT NULL,
                ""TransactionDate"" TEXT NOT NULL,
                ""Reference"" TEXT NOT NULL,
                ""Description"" TEXT NULL,
                ""BalanceAfter"" TEXT NULL
            );
        ");

        // 1. Seed Roles
        string[] roles = ["Customer", "SupportAgent", "Administrator"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Demo Customer Users (4 standardized customer accounts)
        await EnsureUserAsync(
            userManager,
            email: "shreeyam@wmbanking.com",
            password: "shreeyam123",
            role: "Customer",
            fullName: "Shreeyam Acharya",
            customerId: "WM-CUST-90210",
            accountNumber: "4820-9182-7364",
            tier: "Platinum Wealth",
            balance: 42850.75m,
            phone: "+1 (555) 234-8901",
            monthsAgo: 6);

        await EnsureUserAsync(
            userManager,
            email: "himal@wmbanking.com",
            password: "himal123",
            role: "Customer",
            fullName: "Himal Everest",
            customerId: "WM-CUST-11840",
            accountNumber: "9012-3456-7890",
            tier: "Standard",
            balance: 12500.00m,
            phone: "+1 (555) 678-4321",
            monthsAgo: 3);

        await EnsureUserAsync(
            userManager,
            email: "nadi@wmbanking.com",
            password: "nadi123",
            role: "Customer",
            fullName: "Nadi Karnali",
            customerId: "WM-CUST-44120",
            accountNumber: "5531-8290-4102",
            tier: "Gold Business",
            balance: 28400.00m,
            phone: "+1 (555) 412-7780",
            monthsAgo: 4);

        await EnsureUserAsync(
            userManager,
            email: "taal@wmbanking.com",
            password: "taal123",
            role: "Customer",
            fullName: "Taal Phewa",
            customerId: "WM-CUST-77402",
            accountNumber: "6194-2058-3317",
            tier: "Platinum Wealth",
            balance: 65200.00m,
            phone: "+1 (555) 903-1145",
            monthsAgo: 5);

        // 3. Seed Demo Support Agent User
        await EnsureUserAsync(
            userManager,
            email: "shree-support@wmbanking.com",
            password: "shree-support123",
            role: "SupportAgent",
            fullName: "SHREE-SUPPORT",
            customerId: "WM-AGENT-001",
            accountNumber: "AGENT-INTERNAL",
            tier: "Staff Specialist",
            balance: 0.00m,
            phone: "+1 (555) 800-4321",
            monthsAgo: 12);

        // 4. Seed Banking Products Catalog
        if (!await context.BankingProducts.AnyAsync())
        {
            var products = new List<BankingProduct>
            {
                new()
                {
                    Code = "PRD-SAV-01",
                    Name = "High-Yield Platinum Savings",
                    Category = ProductCategory.SavingsAccount,
                    Description = "Earn industry-leading interest on your liquid cash with automated daily compounding and zero maintenance fees.",
                    InterestRate = 4.85m,
                    MinimumDeposit = 500.00m,
                    MaxLimit = 5000000.00m,
                    Features = "Daily compounding interest;No monthly maintenance fees;Instant ATM withdrawals;FDIC insured up to $250,000",
                    BadgeText = "Most Popular"
                },
                new()
                {
                    Code = "PRD-CHK-02",
                    Name = "Wealth Premier Checking",
                    Category = ProductCategory.CheckingAccount,
                    Description = "Designed for high-net-worth everyday banking with worldwide unlimited ATM fee rebates and premium metal card.",
                    InterestRate = 1.25m,
                    MinimumDeposit = 1000.00m,
                    MaxLimit = 2000000.00m,
                    Features = "Worldwide ATM fee rebates;Complimentary metallic debit card;Dedicated private banker line;Contactless mobile pay",
                    BadgeText = "Zero Fees"
                },
                new()
                {
                    Code = "PRD-CD-03",
                    Name = "12-Month Fixed Term CD",
                    Category = ProductCategory.FixedDeposit,
                    Description = "Lock in a guaranteed high-yield return for 12 months with fixed maturity benefits and reinvestment flexibility.",
                    InterestRate = 5.20m,
                    MinimumDeposit = 2500.00m,
                    MaxLimit = 10000000.00m,
                    Features = "Guaranteed 5.20% fixed return;Early renewal bonus;Quarterly interest payout option;Protected principal",
                    BadgeText = "Guaranteed Return"
                },
                new()
                {
                    Code = "PRD-CRD-04",
                    Name = "WM Apex Infinite Credit Card",
                    Category = ProductCategory.CreditCard,
                    Description = "Elite tier credit card with 3% cash back on all commercial and lifestyle purchases, concierge, and airport lounge access.",
                    InterestRate = 18.99m,
                    MinimumDeposit = 0.00m,
                    MaxLimit = 50000.00m,
                    Features = "3% cashback on all categories;Global airport lounge access;Travel & fraud insurance;No foreign transaction fees",
                    BadgeText = "Exclusive"
                },
                new()
                {
                    Code = "PRD-LON-05",
                    Name = "Commercial Growth Loan",
                    Category = ProductCategory.PersonalLoan,
                    Description = "Flexible financing designed to support business expansion, technology modernization, and working capital needs.",
                    InterestRate = 6.45m,
                    MinimumDeposit = 10000.00m,
                    MaxLimit = 1000000.00m,
                    Features = "Competitive fixed rates from 6.45%;Flexible repayment terms up to 10 years;No early payoff penalties;Fast approval",
                    BadgeText = "Fast Funding"
                }
            };

            await context.BankingProducts.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        // 5. Seed Initial Ledger Transactions (ProductApplications, KycDocuments, and SupportTickets remain empty until submitted by customers)
        if (!await context.Transactions.AnyAsync())
        {
            var initialTransactions = new List<Transaction>
            {
                new()
                {
                    FromAccountNumber = "INTERNAL-TREASURY",
                    ToAccountNumber = "4820-9182-7364",
                    Amount = 45000.00m,
                    TransactionType = TransactionType.Credit,
                    TransactionDate = DateTime.UtcNow.AddDays(-20),
                    Reference = "TXN-2026-10001",
                    Description = "Initial Account Opening Deposit",
                    BalanceAfter = 45000.00m
                },
                new()
                {
                    FromAccountNumber = "4820-9182-7364",
                    ToAccountNumber = "UTIL-8921-ELEC",
                    Amount = 149.25m,
                    TransactionType = TransactionType.Debit,
                    TransactionDate = DateTime.UtcNow.AddDays(-10),
                    Reference = "TXN-2026-10045",
                    Description = "Seattle City Light - Utility Autopay",
                    BalanceAfter = 44850.75m
                },
                new()
                {
                    FromAccountNumber = "4820-9182-7364",
                    ToAccountNumber = "9012-3456-7890",
                    Amount = 2000.00m,
                    TransactionType = TransactionType.Debit,
                    TransactionDate = DateTime.UtcNow.AddDays(-3),
                    Reference = "TXN-2026-10112",
                    Description = "Consulting Fee Advance to Himal Everest",
                    BalanceAfter = 42850.75m
                },
                new()
                {
                    FromAccountNumber = "4820-9182-7364",
                    ToAccountNumber = "9012-3456-7890",
                    Amount = 2000.00m,
                    TransactionType = TransactionType.Credit,
                    TransactionDate = DateTime.UtcNow.AddDays(-3),
                    Reference = "TXN-2026-10112",
                    Description = "Consulting Fee Advance from Shreeyam Acharya",
                    BalanceAfter = 12500.00m
                }
            };

            await context.Transactions.AddRangeAsync(initialTransactions);
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string role,
        string fullName,
        string customerId,
        string accountNumber,
        string tier,
        decimal balance,
        string phone,
        int monthsAgo)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            CustomerId = customerId,
            AccountNumber = accountNumber,
            Tier = tier,
            AccountBalance = balance,
            PhoneNumber = phone,
            PhoneNumberConfirmed = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-monthsAgo),
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
