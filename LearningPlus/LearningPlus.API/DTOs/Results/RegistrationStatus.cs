namespace LearningPlus.API.DTOs.Results
{
    public enum RegistrationStatus
    {
        Success,
        EmailAlreadyExists,
        MobileAlreadyExists,
        StudentRegistrationClosed,
        CredentialExists,
        RegistrationFailed
    }
}
