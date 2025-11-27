using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestApi.Interface;
using RestApi.Models;

namespace RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentManager _enrollmentManager;
        public EnrollmentController(IEnrollmentManager enrollmentManager)
        {
            _enrollmentManager = enrollmentManager;
        }
        [HttpGet]
        public async Task<ActionResult<List<Enrollment>>> GetAllEnrollments()
        {
            var enrollments = await _enrollmentManager.GetAllAsync();
            return Ok(enrollments);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        public async Task<ActionResult<Enrollment>> GetEnrollmentById([FromRoute] int id)
        {
            var enrollment = await _enrollmentManager.GetByIdAsync(id);
            return Ok(enrollment);
        }

        [HttpPost]
        public async Task<IActionResult> AddEnrollment([FromBody] Enrollment enrollment)
        {
            await _enrollmentManager.AddAsync(enrollment);
            return Ok("Enrollment added succesfully");
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IActionResult> DeleteEnrollment([FromRoute] int id)
        {
            await _enrollmentManager.DeleteByIdAsync(id);
            return Ok("Enrollment deleted succesfully");
        }

        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> UpdateEnrollment([FromBody] Enrollment enrollment)
        {
            await _enrollmentManager.UpdateAsync(enrollment);
            return Ok("Enrollment Updated succesfully");
        }
    }
}
