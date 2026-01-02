using Microsoft.AspNetCore.Mvc;

namespace Task_5.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentController(DepartmentService service)
        {
            _service = service;
        }
        [HttpGet]

        public IActionResult Get()
        {
            var result = _service.GetAllDepartments();
            return Ok(result);
        }
        
    }
}
