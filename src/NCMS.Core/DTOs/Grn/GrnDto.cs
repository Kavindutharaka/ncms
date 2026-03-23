namespace NCMS.Core.DTOs.Grn;

public class GrnDto
{
    public int Id { get; set; }
    public string GrnNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public string ReceivedByName { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public string? Notes { get; set; }
    public List<GrnItemDto> Items { get; set; } = new();
}

public class GrnItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
}

public class CreateGrnRequest
{
    public int SupplierId { get; set; }
    public DateTime ReceivedDate { get; set; }
    public string? Notes { get; set; }
    public List<CreateGrnItemRequest> Items { get; set; } = new();
}

public class CreateGrnItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
