namespace NCMS.Core.Entities;

public class KotItem
{
    public int Id { get; set; }
    public int KotId { get; set; }
    public int OrderItemId { get; set; }
    public decimal Quantity { get; set; }

    public KotTicket Kot { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}
