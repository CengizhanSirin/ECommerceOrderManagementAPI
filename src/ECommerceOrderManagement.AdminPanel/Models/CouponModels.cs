using System.ComponentModel.DataAnnotations;

namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed record CouponListItem(
    Guid Id,
    string Code,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal MinimumOrderAmount,
    DateTime StartsAtUtc,
    DateTime EndsAtUtc,
    int UsageLimit,
    int UsageLimitPerUser,
    int TotalUsageCount,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed record CouponDetail(
    Guid Id,
    string Code,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal MinimumOrderAmount,
    DateTime StartsAtUtc,
    DateTime EndsAtUtc,
    int UsageLimit,
    int UsageLimitPerUser,
    int TotalUsageCount,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public int RemainingUsage => Math.Max(UsageLimit - TotalUsageCount, 0);

    public int UsagePercent => UsageLimit == 0 ? 0 : (int)Math.Min(100, Math.Round(TotalUsageCount * 100.0 / UsageLimit));

    public bool HasNotStarted => StartsAtUtc > DateTime.UtcNow;

    public bool HasExpired => EndsAtUtc < DateTime.UtcNow;

    public bool IsUsableNow => IsActive && !HasNotStarted && !HasExpired && RemainingUsage > 0;
}

public sealed record CreateCouponRequest(
    string Code,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal MinimumOrderAmount,
    DateTime StartsAtUtc,
    DateTime EndsAtUtc,
    int UsageLimit,
    int UsageLimitPerUser);

public sealed class CouponFormModel
{
    [Required(ErrorMessage = "Kupon kodu zorunludur.")]
    [MaxLength(FieldLimits.CouponCode, ErrorMessage = "Kupon kodu en fazla 50 karakter olabilir.")]
    public string Code { get; set; } = string.Empty;

    public DiscountType DiscountType { get; set; } = DiscountType.Percentage;

    [Range(0.01, 1_000_000, ErrorMessage = "İndirim değeri 0'dan büyük olmalıdır.")]
    public decimal DiscountValue { get; set; } = 10;

    [Range(0, 1_000_000, ErrorMessage = "Minimum sipariş tutarı negatif olamaz.")]
    public decimal MinimumOrderAmount { get; set; }

    public DateTime StartsAtLocal { get; set; } = DateTime.Now.Date;

    public DateTime EndsAtLocal { get; set; } = DateTime.Now.Date.AddDays(30);

    [Range(1, int.MaxValue, ErrorMessage = "Toplam kullanım limiti en az 1 olmalıdır.")]
    public int UsageLimit { get; set; } = 100;

    [Range(1, int.MaxValue, ErrorMessage = "Kişi başı limit en az 1 olmalıdır.")]
    public int UsageLimitPerUser { get; set; } = 1;
}