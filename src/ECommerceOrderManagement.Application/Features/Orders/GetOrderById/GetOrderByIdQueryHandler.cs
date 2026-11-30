using ECommerceOrderManagement.Application.Common.Abstractions.Authentication;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Orders.GetOrderById;

internal sealed class GetOrderByIdQueryHandler(IOrderQueries orderQueries, ICurrentUser currentUser) : IQueryHandler<GetOrderByIdQuery, GetOrderByIdResponse>
{
    public async Task<Result<GetOrderByIdResponse>> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order = await orderQueries.GetByIdAsync(query.OrderId, cancellationToken);

        if (order is null)
        {
            return Result<GetOrderByIdResponse>.Failure(OrderErrors.NotFound(query.OrderId));
        }

        var isAdmin = currentUser.Roles.Contains(ApplicationRoles.Admin);

        if (!isAdmin && order.CustomerId != currentUser.UserId)
        {
            return Result<GetOrderByIdResponse>.Failure(OrderErrors.NotFound(query.OrderId));
        }

        return Result<GetOrderByIdResponse>.Success(order);
    }
}