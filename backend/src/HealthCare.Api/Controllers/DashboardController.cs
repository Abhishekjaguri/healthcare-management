using HealthCare.Application.Features.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = AppRoles.FrontDesk)]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    [HttpGet("front-desk")]
    public async Task<ActionResult<DashboardStatsDto>> FrontDesk(CancellationToken ct) =>
        Ok(await dashboard.GetStatsAsync(ct));
}
