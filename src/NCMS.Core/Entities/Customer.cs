namespace NCMS.Core.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ICollection<CustomerCreditTransaction> CreditTransactions { get; set; } = new List<CustomerCreditTransaction>();
}
