using Microsoft.AspNetCore.Mvc;

namespace LearningPlus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TesrController :ControllerBase
    {
        [HttpGet("test-exception")]
        public IActionResult TestException()
        {
            throw new Exception("Testing global exception filter");
        }
    }
}
