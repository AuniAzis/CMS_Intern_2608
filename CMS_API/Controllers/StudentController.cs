using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CMS_Business.Repository.IRepository;
using CMS_Common;
using CMS_Models;
using CMS_DataAccess;

namespace CMSWeb_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    return Ok(await _studentRepository.GetAll());
        //}

        [HttpGet]
        public async Task<IActionResult> GetAllByIsActive()
        {
            return Ok(await _studentRepository.GetStudentIsActive());
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> Get(int Id)
        {
            if (Id == null || Id == 0)
            {
                return BadRequest(new ErrorModelDTO()
                {
                    ErrorMessage = "Invalid Id",
                    StatusCode = StatusCodes.Status400BadRequest
                });
            }

            var student = await _studentRepository.Get(Id);
            if (student == null)
            {
                return BadRequest(new ErrorModelDTO()
                {
                    ErrorMessage = "Invalid Id",
                    StatusCode = StatusCodes.Status404NotFound
                });
            }

            return Ok(student);
        }
    }
}
