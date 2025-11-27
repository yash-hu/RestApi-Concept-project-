using Microsoft.AspNetCore.Mvc;
using RestApi.Interface;
using RestApi.Models;

namespace RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentManager _studentManager;
        public StudentController(IStudentManager studentManager)
        {
            _studentManager = studentManager;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAllStudents()
        {
            var students = await _studentManager.GetAllAsync();
            return Ok(students);
        }

        [HttpGet]
        [Route("GetAllWithEnrollments")]
        public async Task<ActionResult<List<Student>>> GetAllWithEnrollments()
        {
            var students = await _studentManager.GetAllWithEnrollmentsAsync();
            return Ok(students);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        public async Task<ActionResult<Student>> GetStudentById([FromRoute] int id)
        {
            var student = await _studentManager.GetByIdAsync(id);
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent([FromBody] Student student)
        {
            await _studentManager.AddAsync(student);
            return Ok("student added succesfully");
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IActionResult> DeleteStudent([FromRoute] int id)
        {
            await _studentManager.DeleteByIdAsync(id);
            return Ok("student deleted succesfully");
        }

        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> UpdateStudent([FromBody] Student student)
        {
            await _studentManager.UpdateAsync(student);
            return Ok("student Updated succesfully");
        }
    }

}
