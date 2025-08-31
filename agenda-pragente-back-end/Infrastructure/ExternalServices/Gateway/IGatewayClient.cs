using agendaPRAgente.Infrastructure.ExternalServices.Gateway.Asaas.Models;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway.Models;

namespace agendaPRAgente.Infrastructure.ExternalServices.Gateway
{
    public interface IGatewayClient
    {
        Task<CustomerRequest> CreateCustomer(CustomerRequest request);
        Task<bool> CreateSubscription(SubscriptionRequest request);

    }
}
