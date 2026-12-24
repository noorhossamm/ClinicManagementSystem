using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//[ProduceResponseType]
//attrbiute help in documentayion of expected response types relevant to swagger
//On Level of end point if not all end points share same expected
//On Level of the copntroller if all end points share same expected [500]
namespace ClinicManagementSystem.Controllers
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
        //GET: //BaseUrl/api/clinics
        //200 with shaping data-500
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>>GetAll(CancellationToken ct)
        {
            var clincs = await _clinicService.GetAllClinicsAsync(ct);

            return Ok(clincs);
        }




        //GET :baseUrl/api/clinics
        //200 with shaping
        //404 Not Found
        //500 server error
        [HttpGet("{id:int}")]//template => affect url api/clinics/id
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<ClinicDto>>GetById(int id,CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }


        //POST: //BaseUrl/api/Clinics
        //201 with shaping
        //400 Validation [Bad Request]
        //500 Server error
        //409 Confilict

        [ProducesResponseType<ClinicDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]


        [HttpPost]
        public async Task<ActionResult<ClinicDto>>Create(CreateClinicDto dto,CancellationToken ct)
        {
            var clinic = await _clinicService.CreateClinicAsync(dto, ct); //RESPONSE Body

            return CreatedAtAction(nameof(GetById),new {id=clinic.Id},clinic); //Location:  // api/Clinics/6 In Response Headers

            //ActionName:action that can retreive created resource
            //Route values :values required to retreive created resource
            //Value :Created resource that will be in body of the response

            //Status Code =201
        }


      //PUT:  //BaseUrl/api/Clinics/6
        [HttpPut("{id:int}")]
        //204 without shaping
        //404 Not Found
        //400 Bad Request
        // 500 server error

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Update(int id,UpdateClinicDto dto,CancellationToken ct)
        {
            return await _clinicService.UpdateClinicAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        //204 -404
        //Patch:  //BaseUrl/api/Clinics/6

        [HttpPatch("{id:int}/status")]
        //204 without shaping
        //404 Not Found
        //400 Bad Request
        // 500 server error
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult>ChangeStatus(int id,UpdateClinicStatusDto dto,CancellationToken ct)
        {
            return await _clinicService.ChangeClinicStatusAsync(id, dto, ct)?NoContent():NotFound();
        }

        [HttpDelete("{id:int}")]

        //204 without shaping
        // 404 not found
        // 500 server error
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult>Delete(int id,CancellationToken ct)
        {
            return await _clinicService.DeleteClinicAsync(id, ct) ? NoContent() : NotFound();
        }



    }
}
