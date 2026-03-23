namespace NCMS.Core.Entities;

public class GoodsReceivedNote
{
    public int Id { get; set; }
    public string GrnNumber { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime ReceivedDate { get; set; }
    public int ReceivedById { get; set; }
    public decimal TotalCost { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public Supplier Supplier { get; set; } = null!;
    public User ReceivedBy { get; set; } = null!;
    public ICollection<GrnItem> Items { get; set; } = new List<GrnItem>();
}
