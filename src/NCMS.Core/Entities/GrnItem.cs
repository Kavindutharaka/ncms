namespace NCMS.Core.Entities;

public class GrnItem
{
    public int Id { get; set; }
    public int GrnId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }

    public GoodsReceivedNote Grn { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
