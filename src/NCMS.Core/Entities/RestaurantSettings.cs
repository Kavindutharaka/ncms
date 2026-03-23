namespace NCMS.Core.Entities;

public class RestaurantSettings
{
    public int Id { get; set; }
    public string RestaurantName { get; set; } = "My Restaurant";
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public DateTime UpdatedAt { get; set; } = LkTime.Now;
}
