using ClinicManagement.Entities.Doctors;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        // GET : BaseUrl/api/Doctors
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
            => Ok(await _doctorService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        // GET : BaseUrl/api/Doctors/id
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        // POST : BaseUrl/api/Doctors
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        // PUT : BaseUrl/api/Doctors/id
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
            => await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        // DELETE : BaseUrl/api/Doctors/id
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}
