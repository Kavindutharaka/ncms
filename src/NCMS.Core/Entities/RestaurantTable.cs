namespace NCMS.Core.Entities;

public class RestaurantTable
{
    public int Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int LocationX { get; set; }
    public int LocationY { get; set; }
    public string Status { get; set; } = "Available"; // Available, Occupied, Reserved, Maintenance
    public bool IsActive { get; set; } = true;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<TableReservation> Reservations { get; set; } = new List<TableReservation>();
}
