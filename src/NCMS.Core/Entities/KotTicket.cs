namespace NCMS.Core.Entities;

public class KotTicket
{
    public int Id { get; set; }
    public string KotNumber { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Preparing, Ready
    public DateTime CreatedAt { get; set; } = LkTime.Now;
    public DateTime? PreparedAt { get; set; }
    public DateTime? ReadyAt { get; set; }

    public Order Order { get; set; } = null!;
    public ICollection<KotItem> Items { get; set; } = new List<KotItem>();
}
