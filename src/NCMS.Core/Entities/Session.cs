namespace NCMS.Core.Entities;

public class Session
{
    public int Id { get; set; }
    public string SessionNumber { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = LkTime.Now;
    public DateTime? EndedAt { get; set; }
    public int StartedById { get; set; }
    public User StartedBy { get; set; } = null!;
    public string Status { get; set; } = "Open"; // Open, Closed
}
