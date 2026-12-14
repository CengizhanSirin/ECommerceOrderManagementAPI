namespace ECommerceOrderManagement.AdminPanel.Models;

public static class FieldLimits
{
    public const int CategoryName = 150;
    public const int CategorySlug = 180;
    public const int CategoryDescription = 1000;

    public const int BrandName = 150;
    public const int BrandSlug = 180;
    public const int BrandDescription = 1000;

    public const int ProductName = 200;
    public const int ProductSlug = 220;
    public const int ProductSku = 100;
    public const int ProductDescription = 4000;
    public const int Currency = 3;

    public const int Url = 2048;

    public const int CouponCode = 50;
    public const int CancelReason = 500;
    public const int StockReason = 500;

    public const int ProductSearch = 200;
    public const int OrderSearch = 50;
    public const int InventorySearch = 100;
    public const int CouponSearch = 50;
}