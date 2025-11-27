using Microsoft.AspNetCore.Mvc;
using RestApi.Interface;
using RestApi.Models;

namespace RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectManager _subjectManager;
        public SubjectController(ISubjectManager subjectManager)
        {
            _subjectManager = subjectManager;
        }
        [HttpGet]
        public async Task<ActionResult<List<Subject>>> GetAllSubjects()
        {
            var subjects = await _subjectManager.GetAllAsync();
            return Ok(subjects);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        public async Task<ActionResult<Subject>> GetSubjectById([FromRoute] int id)
        {
            var subject = await _subjectManager.GetByIdAsync(id);
            return Ok(subject);
        }

        [HttpPost]
        public async Task<IActionResult> AddSubject([FromBody] Subject subject)
        {
            await _subjectManager.AddAsync(subject);
            return Ok("Subject added succesfully");
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IActionResult> DeleteSubject([FromRoute] int id)
        {
            await _subjectManager.DeleteByIdAsync(id);
            return Ok("Subject deleted succesfully");
        }

        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> UpdateSubject([FromBody] Subject subject)
        {
            await _subjectManager.UpdateAsync(subject);
            return Ok("Subject Updated succesfully");
        }
    }
}
