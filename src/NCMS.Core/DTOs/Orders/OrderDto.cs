namespace NCMS.Core.DTOs.Orders;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int TableId { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public int WaiterId { get; set; }
    public string WaiterName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class OrderItemDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public bool IsPackageHeader { get; set; }
    public int? PackageId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool HasServiceCharge { get; set; }
    public decimal ServiceChargePercent { get; set; }
    public string KotStatus { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public class CreateOrderRequest
{
    public int TableId { get; set; }
    public int WaiterId { get; set; }
}

public class AddOrderItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public string? Notes { get; set; }
}
