using CRUD2.Models;
using CRUD2.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllStudent();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetStudentById(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student employee)
        {
            var result = await _service.AddStudent(employee);
            return Ok(result);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student employee)
        {
            if (id != employee.StudentId) return BadRequest();
            var result = await _service.UpdateStudent(employee);
            if (result > 0)
                return Ok("Updated successfully.");
            else 
                return BadRequest();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStudent(id);
            return Ok("Student deleted successfully");
        }

    }
}
