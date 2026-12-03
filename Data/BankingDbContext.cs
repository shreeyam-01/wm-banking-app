using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WmBankingApp.Models;

namespace WmBankingApp.Data;

public class BankingDbContext : IdentityDbContext<ApplicationUser>
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options)
        : base(options)
    {
    }

    public DbSet<BankingProduct> BankingProducts => Set<BankingProduct>();
    public DbSet<ProductApplication> ProductApplications => Set<ProductApplication>();
    public DbSet<KycDocument> KycDocuments => Set<KycDocument>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketAiInsight> TicketAiInsights => Set<TicketAiInsight>();
    public DbSet<CustomerNotification> CustomerNotifications => Set<CustomerNotification>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure SupportTicket -> TicketAiInsight 1:1 relationship
        builder.Entity<SupportTicket>()
            .HasOne(t => t.AiInsight)
            .WithOne(a => a.SupportTicket)
            .HasForeignKey<TicketAiInsight>(a => a.SupportTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Precision configurations for monetary amounts
        builder.Entity<ApplicationUser>()
            .Property(u => u.AccountBalance)
            .HasColumnType("TEXT"); // SQLite decimal storage

        builder.Entity<BankingProduct>()
            .Property(p => p.InterestRate)
            .HasColumnType("TEXT");

        builder.Entity<BankingProduct>()
            .Property(p => p.MinimumDeposit)
            .HasColumnType("TEXT");

        builder.Entity<BankingProduct>()
            .Property(p => p.MaxLimit)
            .HasColumnType("TEXT");

        builder.Entity<ProductApplication>()
            .Property(a => a.RequestedAmount)
            .HasColumnType("TEXT");

        builder.Entity<ProductApplication>()
            .Property(a => a.AnnualIncome)
            .HasColumnType("TEXT");

        builder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("TEXT");

        builder.Entity<Transaction>()
            .Property(t => t.BalanceAfter)
            .HasColumnType("TEXT");
    }
}
