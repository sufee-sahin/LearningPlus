using LearningPlus.API.DTOs;
using LearningPlus.API.DTOs.Results;
using LearningPlus.API.Models;
namespace LearningPlus.API.BusinessLogic.Interfaces
{
    public interface IAuthBL
    {
        Task<RegistrationResult> RegisterUserAsync(RegistrationDTO registrationDTO);
        Task<LoginResult> LoginUserAsync(LoginDTO loginDTO);
    }
}