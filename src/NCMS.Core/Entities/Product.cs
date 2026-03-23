namespace NCMS.Core.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; } = 10.00m;
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ProductCategory Category { get; set; } = null!;
    public StockLevel? StockLevel { get; set; }
}
