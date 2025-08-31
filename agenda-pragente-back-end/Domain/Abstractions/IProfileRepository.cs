using agendaPRAgente.Domain.Entity;
using agendaPRAgente.Domain.Entities;

namespace agendaPRAgente.Domain.Abstractions
{
    public interface IProfileRepository : IRepository<Profile>
    {
        Task<Profile> GetUserByEmail(string email);
        Task<VerificationCode> GetVerificationCodeByTelephone(string telephone);
        Task SaveValidationCode(string? code, string telephone);
    }
}
