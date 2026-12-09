using ECommerceOrderManagement.API.Common.Controllers;
using ECommerceOrderManagement.API.Features.Notifications.GetFailedNotifications;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Features.Notifications.DismissFailedNotification;
using ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;
using ECommerceOrderManagement.Application.Features.Notifications.RetryFailedNotification;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceOrderManagement.API.Features.Notifications;

[Authorize(Roles = ApplicationRoles.Admin)]
[Route("api/notifications/failed")]
public sealed class NotificationsController(ISender sender) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<PagedResult<GetFailedNotificationsItemResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetFailedNotifications([FromQuery] GetFailedNotificationsRequest request, CancellationToken cancellationToken)
    {
        var query = new GetFailedNotificationsQuery(request.Status, request.PageNumber, request.PageSize);

        var result = await sender.Send(query, cancellationToken);

        return HandleResult(result);
    }


    [HttpPost("{notificationId:guid}/retry")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RetryFailedNotification([FromRoute] Guid notificationId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RetryFailedNotificationCommand(notificationId), cancellationToken);

        return HandleNoContent(result);
    }


    [HttpPost("{notificationId:guid}/dismiss")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DismissFailedNotification([FromRoute] Guid notificationId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DismissFailedNotificationCommand(notificationId), cancellationToken);

        return HandleNoContent(result);
    }
}