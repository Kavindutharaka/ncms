namespace NCMS.Core.DTOs.Stock;

public class StockLevelDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime LastUpdated { get; set; }
}
