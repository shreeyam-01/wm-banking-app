namespace WmBankingApp.Models;

public enum ProductCategory
{
    SavingsAccount,
    CheckingAccount,
    FixedDeposit,
    PersonalLoan,
    HomeMortgage,
    CreditCard,
    WealthManagement
}

public class BankingProduct
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; // e.g. "PRD-SAV-01"
    public string Name { get; set; } = string.Empty;
    public ProductCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal InterestRate { get; set; } // Annual percentage rate
    public decimal MinimumDeposit { get; set; }
    public decimal MaxLimit { get; set; }
    public string Features { get; set; } = string.Empty; // Semicolon-separated highlights
    public bool IsActive { get; set; } = true;
    public string BadgeText { get; set; } = string.Empty; // e.g. "Most Popular", "High Yield"
}
