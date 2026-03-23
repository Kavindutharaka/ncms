namespace NCMS.Core.DTOs.QuickBills;

public class QuickBillDto
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal ServiceChargeAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<QuickBillItemDto> Items { get; set; } = new();
    public List<QuickBillPaymentDto> Payments { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue { get; set; }
}

public class QuickBillItemDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public bool IsPackageHeader { get; set; }
    public int? PackageId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public string? Notes { get; set; }
    public decimal LineTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
}

public class QuickBillPaymentDto
{
    public int Id { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; }
}

public class CreateQuickBillRequest
{
    public string? Notes { get; set; }
}

public class AddQuickBillItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal DiscountPercent { get; set; } = 0;
    public string? Notes { get; set; }
}

public class UpdateQuickBillScRequest
{
    public decimal ServiceChargeAmount { get; set; }
}

public class AddQuickBillPaymentRequest
{
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public int? CreditCustomerId { get; set; }
}

public class AddQuickBillPackageRequest
{
    public int PackageId { get; set; }
    public List<int>? SelectedOptionalItemIds { get; set; }
}
