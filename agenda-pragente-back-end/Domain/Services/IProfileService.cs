using agendaPRAgente.Domain.Entities;
using agendaPRAgente.Domain.Requests;

namespace agendaPRAgente.Domain.Services
{
    public interface IProfileService
    {
        Task<Profile> Get(Guid Id);
        Task Create(ProfileRequest request);
        Task<Profile> GetByEmail(string email);

        Task<bool> ValidateVerificationCode(string code, string telephone);
        Task<string> Onboarding(string authCode, string phoneNumberId);
    }
}
