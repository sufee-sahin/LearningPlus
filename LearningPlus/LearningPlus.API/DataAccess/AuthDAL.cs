using LearningPlus.API.Data;
using LearningPlus.API.DataAccess.Interfaces;
using LearningPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.DataAccess
{
    public class AuthDAL :IAuthDAL
    {
        //dependency injection of the database context
        private readonly ELearningPlusDbContext _context;
        public AuthDAL(ELearningPlusDbContext context)
        {
            _context = context;
        }
        //method to check if the email or mobile number already exists in the database
        public async Task<bool> IsEmailExistsAsync(string email)
        {
           return await _context.MstUsers.AnyAsync(u=>u.TxtEmail == email);
        }
        public async Task<bool> IsMobileExistsAsync(string mobileNo)
        {
            return await _context.MstUsers.AnyAsync(u=>u.TxtMobileNo == mobileNo);
        }
        //method to register a new user in the database
        public async Task<bool> RegisterUserAsync(MstUser user)
        {
             _context.MstUsers.Add(user);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
        //method to get the student role from the database
        public async Task<MstRole?> GetStudentRoleAsync()
        {
            return await _context.MstRoles.FirstOrDefaultAsync(r => r.TxtRoleName == "Student" && r.FlagActive);
        }
        public async Task<MstUser?> GetUserByEmailOrMobileAsync(string emailOrMobile)
        {
            MstUser? user;
            bool iEmail = emailOrMobile.Contains("@");
            if (iEmail)
            {
                user = await _context.MstUsers.AsNoTracking().Include(u=>u.IntRole).FirstOrDefaultAsync(u => u.TxtEmail == emailOrMobile);
            }
            else
            {
                user = await _context.MstUsers.AsNoTracking().Include(u=>u.IntRole).FirstOrDefaultAsync(u=>u.TxtMobileNo == emailOrMobile);
            }
            return user;
        }
    }
}
