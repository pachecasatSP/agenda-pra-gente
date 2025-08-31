using agendaPRAgente.Domain.Requests;

namespace agendaPRAgente.Infrastructure.ExternalServices.MetaServices
{
    public interface IMetaServices
    {
        Task<string> SendVerificationMessage(string phone);

        Task<OnboardingResponse> ExchangeToken(string authCode);

        Task RegisterAccount(string phoneNumberId);
    }
}
