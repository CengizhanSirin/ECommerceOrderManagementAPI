using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class CouponService(ApiClient apiClient)
{
    public Task<ApiResult<PagedResult<CouponListItem>>> GetCouponsAsync(int pageNumber, int pageSize, string? searchTerm, bool? isActive)
    {
        var url = QueryStringBuilder.Build("api/coupons", new Dictionary<string, object?>
        {
            ["PageNumber"] = pageNumber,
            ["PageSize"] = pageSize,
            ["SearchTerm"] = searchTerm,
            ["IsActive"] = isActive
        });

        return apiClient.GetAsync<PagedResult<CouponListItem>>(url);
    }

    public Task<ApiResult<CouponDetail>> GetCouponAsync(Guid couponId) => apiClient.GetAsync<CouponDetail>($"api/coupons/{couponId}");

    public Task<ApiResult<CreatedResponse>> CreateAsync(CouponFormModel form)
    {
        var request = new CreateCouponRequest(
            form.Code.Trim().ToUpperInvariant(),
            form.DiscountType,
            form.DiscountValue,
            form.MinimumOrderAmount,
            form.StartsAtLocal.ToUniversalTime(),
            form.EndsAtLocal.ToUniversalTime(),
            form.UsageLimit,
            form.UsageLimitPerUser);

        return apiClient.PostAsync<CreatedResponse>("api/coupons", request);
    }

    public Task<ApiResult> ActivateAsync(Guid couponId) => apiClient.PostAsync($"api/coupons/{couponId}/activate");

    public Task<ApiResult> DeactivateAsync(Guid couponId) => apiClient.PostAsync($"api/coupons/{couponId}/deactivate");
}