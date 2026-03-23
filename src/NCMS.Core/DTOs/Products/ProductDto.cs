namespace NCMS.Core.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; } = 10.00m;
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
}
