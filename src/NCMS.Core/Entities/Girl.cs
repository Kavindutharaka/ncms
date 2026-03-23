using System.ComponentModel.DataAnnotations.Schema;

namespace NCMS.Core.Entities;

public class Girl
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public decimal CommissionPercent { get; set; } = 0; // 0-100, supports decimals
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ICollection<GirlBillGirl> GirlBills { get; set; } = new List<GirlBillGirl>();
    public ICollection<GirlCommissionPayment> CommissionPayments { get; set; } = new List<GirlCommissionPayment>();
}

public class GirlBill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Open"; // Open, Paid
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ICollection<GirlBillGirl> Girls { get; set; } = new List<GirlBillGirl>();
    public ICollection<GirlBillItem> Items { get; set; } = new List<GirlBillItem>();
    public ICollection<GirlBillPayment> Payments { get; set; } = new List<GirlBillPayment>();

    [NotMapped]
    public decimal SubTotal => Items.Sum(i => i.LineTotal);
    [NotMapped]
    public decimal TotalDiscount => Items.Sum(i => i.DiscountAmount);
    [NotMapped]
    public decimal Total => Items.Sum(i => i.FinalAmount);
    [NotMapped]
    public decimal PaidAmount => Payments.Sum(p => p.Amount);
    [NotMapped]
    public decimal BalanceDue => Math.Max(0, Total - PaidAmount);
}

// Junction: which girls are on which bill
public class GirlBillGirl
{
    public int Id { get; set; }
    public int GirlBillId { get; set; }
    public int GirlId { get; set; }

    public GirlBill GirlBill { get; set; } = null!;
    public Girl Girl { get; set; } = null!;
}

public class GirlBillItem
{
    public int Id { get; set; }
    public int GirlBillId { get; set; }
    public int? ProductId { get; set; }
    public bool IsPackageHeader { get; set; } = false;
    public int? PackageId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; } = 0;
    public bool HasServiceCharge { get; set; } = false;
    public decimal ServiceChargePercent { get; set; } = 0;
    public string? Notes { get; set; }

    public GirlBill GirlBill { get; set; } = null!;
    public Product? Product { get; set; }

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;
    [NotMapped]
    public decimal DiscountAmount => LineTotal * DiscountPercent / 100m;
    [NotMapped]
    public decimal FinalAmount => LineTotal - DiscountAmount;
    [NotMapped]
    public decimal ScLineTotal => HasServiceCharge ? FinalAmount : 0; // Amount that counts toward commission
}

public class GirlBillPayment
{
    public int Id { get; set; }
    public int GirlBillId { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;

    public GirlBill GirlBill { get; set; } = null!;
}

// Commission settlement payment to a girl
public class GirlCommissionPayment
{
    public int Id { get; set; }
    public int GirlId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public DateTime PaidAt { get; set; } = LkTime.Now;

    public Girl Girl { get; set; } = null!;
}
