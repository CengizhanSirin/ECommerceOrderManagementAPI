using ECommerceOrderManagement.API.Common.Controllers;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Features.Dashboard.GetDashboardSummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceOrderManagement.API.Features.Dashboard;

[Authorize(Roles = ApplicationRoles.Admin)]
[Route("api/dashboard")]
public sealed class DashboardController(ISender sender) : BaseApiController
{
    [HttpGet("summary")]
    [ProducesResponseType<GetDashboardSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetDashboardSummaryQuery(), cancellationToken);

        return HandleResult(result);
    }
}
