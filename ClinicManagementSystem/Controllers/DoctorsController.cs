using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(ct);
            return Ok(doctors);
        }




        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int  id , CancellationToken ct)
        {
          var doctor = await  _doctorService.GetDoctorByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }



        [ProducesResponseType<DoctorDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto,CancellationToken ct)
        {
            var result = await _doctorService.CreateDoctorAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new {id=result.Id }, result);
        }




        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update (int id , UpdateDoctorDto dto,CancellationToken ct)
        {
            var result = await _doctorService.UpdateDoctorAsync(id, dto, ct);
            return result ? NoContent() : NotFound();

        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Delete (int id , CancellationToken ct)
        {
           var result = await  _doctorService.DeleteDoctorAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
