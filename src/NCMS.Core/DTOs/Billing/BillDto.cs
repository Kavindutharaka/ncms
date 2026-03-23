namespace NCMS.Core.DTOs.Billing;

public class BillDto
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string TableNumber { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal ServiceChargeTotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue { get; set; }
    public int? CreditCustomerId { get; set; }
    public string? CreditCustomerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BillPaymentDto> Payments { get; set; } = new();
}

public class BillPaymentDto
{
    public int Id { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; }
}

public class GenerateBillRequest
{
    public int OrderId { get; set; }
    public decimal DiscountPercent { get; set; }
}

public class AddPaymentRequest
{
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public int? CreditCustomerId { get; set; }
}
