using LearningPlus.API.BusinessLogic.Interfaces;
using LearningPlus.API.DTOs;
using LearningPlus.API.DTOs.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LearningPlus.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthBL _authBL;
        public AuthController(IAuthBL authBL)
        {
            _authBL = authBL;
        }
        // POST api/auth/student-registration
        [HttpPost("student-registration")]
        public async Task<IActionResult> Register(RegistrationDTO registrationDTO)
        {
            RegistrationResult result = await _authBL.RegisterUserAsync(registrationDTO);

            switch (result.Status)
            {
                case RegistrationStatus.Success:
                    return StatusCode(201, result.Message);

                case RegistrationStatus.EmailAlreadyExists:
                    return StatusCode(409, result.Message);

                case RegistrationStatus.MobileAlreadyExists:
                    return StatusCode(409, result.Message);

                case RegistrationStatus.CredentialExists:
                    return StatusCode(409, result.Message);

                case RegistrationStatus.StudentRegistrationClosed:
                    return StatusCode(403, result.Message);

                case RegistrationStatus.RegistrationFailed:
                    return StatusCode(500, result.Message);

                default:
                    return StatusCode(500, "Unexpected registration result.");
            }
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult>Login([FromBody]LoginDTO loginDTO)
        {
            LoginResult result = await _authBL.LoginUserAsync(loginDTO);
            switch (result.Status)
            {
                case LoginStatus.Success:
                    LoginResponseDTO response = new LoginResponseDTO
                    {
                        UserId = result.User!.IntUserId,
                        Email = result.User.TxtEmail,
                        Role = result.User.IntRole.TxtRoleName,
                        Token = result.Token

                    };
                    return Ok(response);
                case LoginStatus.UserNotFound:
                case LoginStatus.InvalidCredentials:
                    return Unauthorized(new { message = "Invalid email/mobile or password." });
                case LoginStatus.UserNotActive:
                    return StatusCode(403, new { message = "User account is not active." });
                default:
                    return StatusCode(500, new { message = "Unexpected login result." });
            }
        }
    }
}
