using HealthCare.Application.Features.PreAuthorizations;
using HealthCare.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/pre-authorizations")]
[Authorize(Roles = AppRoles.FrontDesk)]
public class PreAuthorizationsController(IPreAuthorizationService preAuthorizations) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PreAuthorizationDto>>> GetAll([FromQuery] PreAuthStatus? status, CancellationToken ct) =>
        Ok(await preAuthorizations.GetAllAsync(status, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PreAuthorizationDto>> GetById(int id, CancellationToken ct) =>
        Ok(await preAuthorizations.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PreAuthorizationDto>> Create(PreAuthorizationRequest request, CancellationToken ct)
    {
        var item = await preAuthorizations.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PreAuthorizationDto>> Update(int id, PreAuthorizationRequest request, CancellationToken ct) =>
        Ok(await preAuthorizations.UpdateAsync(id, request, ct));

    [HttpPost("{id:int}/decision")]
    public async Task<ActionResult<PreAuthorizationDto>> Decide(int id, DecisionRequest request, CancellationToken ct) =>
        Ok(await preAuthorizations.DecideAsync(id, request, ct));
}
