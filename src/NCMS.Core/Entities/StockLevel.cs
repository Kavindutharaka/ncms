namespace NCMS.Core.Entities;

public class StockLevel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; } = 5;
    public DateTime LastUpdated { get; set; } = LkTime.Now;

    public Product Product { get; set; } = null!;
}
