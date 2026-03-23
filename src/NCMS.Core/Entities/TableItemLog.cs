namespace NCMS.Core.Entities;

public class TableItemLog
{
    public int Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string WaiterName { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public DateTime LoggedAt { get; set; } = LkTime.Now;
}
