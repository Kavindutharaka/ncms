namespace NCMS.Core.Entities;

public class CustomerCreditTransaction
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? BillId { get; set; }         // set when type = Credit (from a bill)
    public string Type { get; set; } = "Credit"; // Credit | Settlement
    public decimal Amount { get; set; }      // always positive
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;
    public int CreatedById { get; set; }

    public Customer Customer { get; set; } = null!;
    public Bill? Bill { get; set; }
    public User CreatedBy { get; set; } = null!;
}
