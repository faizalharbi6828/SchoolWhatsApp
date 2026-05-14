namespace SchoolWhatsApp.Domain.Interfaces
{
    public interface ILicenseValidator
    {
        bool IsActivated();
        Task<bool> ActivateAsync(string licenseCode);
        int? GetDaysRemaining();
    }
}