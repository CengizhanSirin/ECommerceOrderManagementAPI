namespace ECommerceOrderManagement.AdminPanel.Models;

public enum OrderStatus
{
    Pending = 1,
    Paid = 2,
    Processing = 3,
    Shipped = 4,
    Delivered = 5,
    Cancelled = 6
}

public enum DiscountType
{
    Percentage = 1,
    FixedAmount = 2
}

public enum StockMovementType
{
    Increase = 1,
    Decrease = 2,
    Reserve = 3,
    Release = 4,
    Sale = 5
}

public static class EnumDisplay
{
    public static string ToDisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Ödeme Bekliyor",
        OrderStatus.Paid => "Ödendi",
        OrderStatus.Processing => "Hazırlanıyor",
        OrderStatus.Shipped => "Kargoda",
        OrderStatus.Delivered => "Teslim Edildi",
        OrderStatus.Cancelled => "İptal Edildi",
        _ => status.ToString()
    };

    public static string ToDisplayName(this DiscountType type) => type switch
    {
        DiscountType.Percentage => "Yüzde",
        DiscountType.FixedAmount => "Sabit Tutar",
        _ => type.ToString()
    };

    public static string ToDisplayName(this StockMovementType type) => type switch
    {
        StockMovementType.Increase => "Giriş",
        StockMovementType.Decrease => "Çıkış",
        StockMovementType.Reserve => "Rezerve",
        StockMovementType.Release => "Rezerv İadesi",
        StockMovementType.Sale => "Satış",
        _ => type.ToString()
    };
}