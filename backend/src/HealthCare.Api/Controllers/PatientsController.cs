using HealthCare.Application.Features.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize(Roles = AppRoles.FrontDesk)]
public class PatientsController(IPatientService patients) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PatientDto>>> GetAll([FromQuery] string? search, CancellationToken ct) =>
        Ok(await patients.GetAllAsync(search, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct) =>
        Ok(await patients.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create(PatientRequest request, CancellationToken ct)
    {
        var patient = await patients.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PatientDto>> Update(int id, PatientRequest request, CancellationToken ct) =>
        Ok(await patients.UpdateAsync(id, request, ct));

    [HttpPost("extract")]
    [RequestSizeLimit(10_000_000)]
    public async Task<ActionResult<PatientRequest>> Extract(ExtractPatientRequest request, CancellationToken ct) =>
        Ok(await patients.ExtractAsync(request, ct));
}
