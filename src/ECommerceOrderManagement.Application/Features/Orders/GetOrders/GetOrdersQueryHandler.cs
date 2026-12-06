using ECommerceOrderManagement.Application.Common.Abstractions.Authentication;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Orders.GetOrders;

internal sealed class GetOrdersQueryHandler(IOrderQueries orderQueries, ICurrentUser currentUser) : IQueryHandler<GetOrdersQuery, PagedResult<GetOrdersItemResponse>>
{
    public async Task<Result<PagedResult<GetOrdersItemResponse>>> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
    {
        Guid? customerId = currentUser.Roles.Contains(ApplicationRoles.Admin)
            ? null
            : currentUser.UserId;

        var pagedOrders = await orderQueries.GetPagedAsync(query, customerId, cancellationToken);

        return Result<PagedResult<GetOrdersItemResponse>>.Success(pagedOrders);
    }
}