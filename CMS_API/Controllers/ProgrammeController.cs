using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Business.Repository.IRepository;
using CMS_Common;
using CMS_Models;

namespace CMSWeb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgrammeController : ControllerBase
    {
        private readonly IProgrammeRepository _programmeRepository;
        public ProgrammeController(IProgrammeRepository programmeRepository)
        {
            _programmeRepository = programmeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _programmeRepository.GetAll());
        }

        [HttpGet("{programmeId}")]
        public async Task<IActionResult> Get(int? programmeId)
        {
            if (programmeId==null || programmeId==0)
            {
                return BadRequest(new ErrorModelDTO()
                {
                    ErrorMessage="Invalid Id",
                    StatusCode=StatusCodes.Status400BadRequest
                });
            }

            var programme = await _programmeRepository.Get(programmeId.Value);
            if (programme==null)
            {
                return BadRequest(new ErrorModelDTO()
                {
                    ErrorMessage="Invalid Id",
                    StatusCode=StatusCodes.Status404NotFound
                });
            }

            return Ok(programme);
        }
    }
}
