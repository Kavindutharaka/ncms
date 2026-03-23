namespace NCMS.Core.Entities;

public class BillPayment
{
    public int Id { get; set; }
    public int BillId { get; set; }
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Credit, OnlineTransfer, Wage
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;
    public int ReceivedById { get; set; }

    public Bill Bill { get; set; } = null!;
    public User ReceivedBy { get; set; } = null!;
}
