namespace NCMS.Core.DTOs.StaffBills;

public class StaffBillDto
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<StaffBillItemDto> Items { get; set; } = new();
    public List<StaffBillPaymentDto> Payments { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue { get; set; }
}

public class StaffBillItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal LineTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string? Notes { get; set; }
}

public class StaffBillPaymentDto
{
    public int Id { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; }
}

public class CreateStaffBillRequest
{
    public string StaffName { get; set; } = string.Empty;
}

public class AddStaffBillItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal DiscountPercent { get; set; } = 0;
    public string? Notes { get; set; }
}

public class AddStaffBillPaymentRequest
{
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public int? CreditCustomerId { get; set; }
}
