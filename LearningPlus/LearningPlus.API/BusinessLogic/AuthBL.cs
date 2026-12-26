
using LearningPlus.API.DataAccess.Interfaces;
using LearningPlus.API.DTOs;
using LearningPlus.API.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Identity;
using LearningPlus.API.Models;
using LearningPlus.API.DTOs.Results;
using LearningPlus.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace LearningPlus.API.BusinessLogic
{
    public class AuthBL : IAuthBL
    {
        // Dependency injection of the data access layer
        private readonly IAuthDAL _authDAL;
        private readonly IPasswordHasher<MstUser> _passwordHasher;
        private readonly ITokenService _tokenService;

        //constructor to inject the dependencies
        public AuthBL(IAuthDAL authDAL, IPasswordHasher<MstUser> passwordHasher, ITokenService tokenService)
        {
            _authDAL = authDAL;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        // Method to register a new user
        public async Task<RegistrationResult> RegisterUserAsync(RegistrationDTO registrationDTO)
        {
            registrationDTO.FirstName = registrationDTO.FirstName.Trim();
            registrationDTO.LastName = registrationDTO.LastName.Trim();
            registrationDTO.Email = registrationDTO.Email.Trim();
            registrationDTO.MobileNo = registrationDTO.MobileNo.Trim();

            // Check whether email and mobile number already exist
            bool isExistsEmail = await _authDAL.IsEmailExistsAsync(registrationDTO.Email);
            bool isExistsMobile = await _authDAL.IsMobileExistsAsync(registrationDTO.MobileNo);

            if (isExistsEmail && isExistsMobile)
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.CredentialExists,
                    Message = "Email and mobile number already exist."
                };
            }
            else if (isExistsEmail)
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.EmailAlreadyExists,
                    Message = "Email already exists."
                };
            }
            else if (isExistsMobile)
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.MobileAlreadyExists,
                    Message = "Mobile number already exists."
                };
            }

            // Retrieve the student role from the database
            var studentRole = await _authDAL.GetStudentRoleAsync();

            if (studentRole == null)
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.StudentRegistrationClosed,
                    Message = "Student registration is currently closed."
                };
            }

            // Create a new user object to be saved in the database
            var user = new MstUser
            {
                IntUserId = Guid.NewGuid(),
                TxtFirstName = registrationDTO.FirstName,
                TxtLastName = registrationDTO.LastName,
                TxtEmail = registrationDTO.Email,
                TxtMobileNo = registrationDTO.MobileNo,
                IntRoleId = studentRole.IntRoleId,
                DtCreated = DateTime.UtcNow,
                FlagActive = true
            };

            user.TxtPasswordHash = _passwordHasher.HashPassword(user, registrationDTO.Password);

            // Save the user and return the registration result
            bool isRegistered = await _authDAL.RegisterUserAsync(user);

            if (isRegistered)
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.Success,
                    Message = "Registration successful."
                };
            }
            else
            {
                return new RegistrationResult
                {
                    Status = RegistrationStatus.RegistrationFailed,
                    Message = "Something went wrong. Please try again later."
                };
            }
        }
        // Method to log in a user
        public async Task<LoginResult> LoginUserAsync(LoginDTO loginDTO)
        {
            // Retrieve user by email or mobile
            MstUser? user = await _authDAL.GetUserByEmailOrMobileAsync(loginDTO.EmailOrMobile);

            // Check whether user exists
            if (user == null)
            {
                return new LoginResult
                {
                    Status = LoginStatus.UserNotFound
                };
            }

            // Check whether account is active
            if (!user.FlagActive)
            {
                return new LoginResult
                {
                    Status = LoginStatus.UserNotActive
                };
            }

            // Verify password
            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(
                user, user.TxtPasswordHash, loginDTO.Password);

            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                return new LoginResult
                {
                    Status = LoginStatus.InvalidCredentials
                };
            }
            string token = _tokenService.GenerateToken(user.IntUserId, user.TxtEmail, user.IntRole.TxtRoleName);

            // Login successful
            return new LoginResult
            {
                Status = LoginStatus.Success,
                User = user,
                Token = token
            };
        }
    }
}
