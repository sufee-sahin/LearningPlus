namespace LearningPlus.API.DTOs.Results
{
    public class RegistrationResult
    {
        public RegistrationStatus Status { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
