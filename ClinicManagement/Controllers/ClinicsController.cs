using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _clinicService.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>>GetById(int id,CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id,ct);

            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto,CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new {id = clinic.Id},clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id,UpdateClinicDto dto,CancellationToken ct)
        {
            return await _clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            return await _clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
        {
            return await _clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();
        }
    }
}
