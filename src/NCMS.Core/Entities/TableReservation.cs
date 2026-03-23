namespace NCMS.Core.Entities;

public class TableReservation
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public DateTime ReservedFrom { get; set; }
    public DateTime ReservedUntil { get; set; }
    public int PartySize { get; set; }
    public string Status { get; set; } = "Confirmed"; // Confirmed, Seated, Completed, Cancelled
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public RestaurantTable Table { get; set; } = null!;
}
