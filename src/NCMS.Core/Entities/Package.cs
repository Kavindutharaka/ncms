namespace NCMS.Core.Entities;

public class Package
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = LkTime.Now;

    public ICollection<PackageItem> Items { get; set; } = new List<PackageItem>();
}

public class PackageItem
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public bool IsOptional { get; set; } = false;
    public string? SelectionGroup { get; set; }

    public Package Package { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
