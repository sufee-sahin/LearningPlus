using LearningPlus.API.DTOs;
using LearningPlus.API.DTOs.Results;
namespace LearningPlus.API.BusinessLogic.Interfaces
{
    public interface IAuthBL
    {
        Task<RegistrationResult> RegisterUserAsync(RegistrationDTO registrationDTO);
    }
}