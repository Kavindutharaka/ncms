namespace NCMS.Core.Entities;

public class Bill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ServiceChargeTotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, PartiallyPaid, Paid, Voided
    public int GeneratedById { get; set; }
    public int? CreditCustomerId { get; set; }   // set when charged to credit account
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public Order Order { get; set; } = null!;
    public User GeneratedBy { get; set; } = null!;
    public Customer? CreditCustomer { get; set; }
    public ICollection<BillPayment> Payments { get; set; } = new List<BillPayment>();
}
