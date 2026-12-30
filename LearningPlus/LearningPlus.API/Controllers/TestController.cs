using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LearningPlus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("test-exception")]
        public IActionResult TestException()
        {
            throw new Exception("Testing global exception filter");
        }
        //test authentication
        [HttpGet("test-authentication")]
        [Authorize]
        public IActionResult TestAuthentication()
        {
            return Ok("Authentication successful!");
        }
    }
}
