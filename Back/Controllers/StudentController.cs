using Back.Interfaces;
using Back.models.studentDTO;
using Back.Services;
using Microsoft.AspNetCore.Mvc;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {

        private readonly ILogger<StudentController> _logger;
        private readonly IStudentBL _studentBL;

        public StudentController(ILogger<StudentController> logger, IStudentBL studentBL)
        {
            _logger = logger;
            _studentBL = studentBL;
        }

        [HttpGet]
        [Route("GetStudents")]
        public ActionResult<List<StudentDTO>> GetStudents()
        {
            return Ok(_studentBL.GetStudents());
        }

        [HttpPost]
        [Route("AddStudent")]
        public ActionResult<StudentDTO> AddStudent([FromBody] StudentDTO dto)
        {
            try
            {
                return Ok(_studentBL.AddStudent(dto));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
