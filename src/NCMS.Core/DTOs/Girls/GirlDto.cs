namespace NCMS.Core.DTOs.Girls;

public class GirlDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public decimal CommissionPercent { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    // Commission summary
    public decimal TotalCommissionEarned { get; set; }
    public decimal TotalCommissionPaid { get; set; }
    public decimal CommissionBalance { get; set; }
}

public class CreateGirlRequest
{
    public string Name { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public decimal CommissionPercent { get; set; } = 0;
}

public class UpdateGirlRequest
{
    public string Name { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public decimal CommissionPercent { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}

public class GirlBillDto
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<GirlBillGirlDto> Girls { get; set; } = new();
    public List<GirlBillItemDto> Items { get; set; } = new();
    public List<GirlBillPaymentDto> Payments { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue { get; set; }
    public List<GirlCommissionBreakdownDto> CommissionBreakdown { get; set; } = new();
}

public class GirlBillGirlDto
{
    public int Id { get; set; }
    public int GirlId { get; set; }
    public string GirlName { get; set; } = string.Empty;
    public decimal CommissionPercent { get; set; }
}

public class GirlBillItemDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public bool IsPackageHeader { get; set; }
    public int? PackageId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public string? Notes { get; set; }
    public decimal LineTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public decimal ScLineTotal { get; set; }
}

public class GirlBillPaymentDto
{
    public int Id { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; }
}

public class GirlCommissionBreakdownDto
{
    public int GirlId { get; set; }
    public string GirlName { get; set; } = string.Empty;
    public decimal CommissionPercent { get; set; }
    public decimal ScTotal { get; set; }
    public decimal CommissionEarned { get; set; }
}

public class CreateGirlBillRequest
{
    public List<int> GirlIds { get; set; } = new();
}

public class AddGirlBillItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal DiscountPercent { get; set; } = 0;
    public string? Notes { get; set; }
}

public class AddGirlBillPaymentRequest
{
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public int? CreditCustomerId { get; set; }
}

public class AddGirlBillPackageRequest
{
    public int PackageId { get; set; }
    public List<int>? SelectedOptionalItemIds { get; set; }
}

public class AddGirlCommissionPaymentRequest
{
    public int GirlId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}

public class GirlCommissionPaymentDto
{
    public int Id { get; set; }
    public int GirlId { get; set; }
    public string GirlName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public DateTime PaidAt { get; set; }
}
