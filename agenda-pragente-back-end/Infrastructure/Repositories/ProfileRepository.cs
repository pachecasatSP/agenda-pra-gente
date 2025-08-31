using agendaPRAgente.Domain.Entity;
using agendaPRAgente.Domain.Abstractions;
using agendaPRAgente.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace agendaPRAgente.Infrastructure.Repositories
{
    public class ProfileRepository : RepositoryBase<Profile>, IProfileRepository
    {
        private AgendaPRAgenteContext _context;
        public ProfileRepository(AgendaPRAgenteContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Profile> GetUserByEmail(string email)
        {
            var result = await _context.Users.Include(x => x.Profile)
                               .Include(x => x.Profile.WabaDetails)
                               .Include(x => x.Profile.Address)
                               .Include(x => x.Profile.ContactPhone)
                               .FirstOrDefaultAsync(x => x.Email == email);

            return result?.Profile!;
        }

        public async Task<VerificationCode> GetVerificationCodeByTelephone(string telephone)
        {
            return await _context.VerificationCodes
                                .OrderBy(x => x.CreatedAt)
                                .LastOrDefaultAsync(x => x.Telephone == telephone);
        }

        public async Task SaveValidationCode(string? code, string telephone)
        {
            _context.VerificationCodes.Add(new VerificationCode()
            {
                Code = code,
                Telephone = telephone
            });

            await _context.SaveChangesAsync();
        }
    }
}
