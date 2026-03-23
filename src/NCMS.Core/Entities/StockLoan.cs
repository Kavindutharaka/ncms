namespace NCMS.Core.Entities;

public class StockLoan
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string PersonName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Status { get; set; } = "Out"; // "Out" | "Returned"
    public DateTime OutAt { get; set; } = LkTime.Now;
    public DateTime? ReturnedAt { get; set; }

    public Product Product { get; set; } = null!;
}
