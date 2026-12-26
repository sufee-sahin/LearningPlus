using LearningPlus.API.Models;

namespace LearningPlus.API.DTOs.Results
{
    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public MstUser? User { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}
