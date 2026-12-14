using System.ComponentModel.DataAnnotations;

namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed class InventoryItem
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public int QuantityOnHand { get; init; }
    public int ReservedQuantity { get; init; }
    public int AvailableQuantity { get; init; }
    public int ReorderLevel { get; init; }
    public bool IsLowStock { get; init; }
    public bool IsOutOfStock { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
}

public sealed class StockMovement
{
    public Guid Id { get; init; }
    public StockMovementType Type { get; init; }
    public int Quantity { get; init; }
    public int QuantityOnHandBefore { get; init; }
    public int QuantityOnHandAfter { get; init; }
    public int ReservedQuantityBefore { get; init; }
    public int ReservedQuantityAfter { get; init; }
    public int AvailableQuantityBefore { get; init; }
    public int AvailableQuantityAfter { get; init; }
    public string? Reason { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public sealed class StockChangeFormModel
{
    private string? _reason;

    [Range(1, int.MaxValue, ErrorMessage = "Miktar 1 veya daha büyük olmalıdır.")]
    public int Quantity { get; set; } = 1;

    [MaxLength(FieldLimits.StockReason, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Reason
    {
        get => _reason;
        set => _reason = FormText.EmptyToNull(value);
    }
}

public sealed class CreateInventoryFormModel
{
    [Range(0, int.MaxValue, ErrorMessage = "Başlangıç stoğu negatif olamaz.")]
    public int InitialQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kritik stok seviyesi negatif olamaz.")]
    public int ReorderLevel { get; set; } = 5;
}