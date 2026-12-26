using LearningPlus.API.Models;

namespace LearningPlus.API.DataAccess.Interfaces
{
    public interface IAuthDAL
    {
       Task<bool> IsEmailExistsAsync(string email);
        Task<bool> IsMobileExistsAsync(string mobileNo);

        Task<bool> RegisterUserAsync(MstUser user);
        Task<MstRole?> GetStudentRoleAsync();

        Task<MstUser?> GetUserByEmailOrMobileAsync(string emailOrMobile);
       

    }
}
