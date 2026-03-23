namespace NCMS.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int TableId { get; set; }
    public int WaiterId { get; set; }
    public string Status { get; set; } = "Open"; // Open, Billed, Paid, Cancelled
    public DateTime CreatedAt { get; set; } = LkTime.Now;
    public DateTime UpdatedAt { get; set; } = LkTime.Now;

    public RestaurantTable Table { get; set; } = null!;
    public User Waiter { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<KotTicket> KotTickets { get; set; } = new List<KotTicket>();
    public Bill? Bill { get; set; }
}
