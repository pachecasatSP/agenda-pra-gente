using agendaPRAgente.Infrastructure.ExternalServices.Gateway;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway.Asaas.Models;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace agendaPRAgente.Infrastructure.ExternalServices.Gateway
{
    public class AsaasGatewayClient : IGatewayClient
    {
        private GatewayConfig _gatewayConfig;

        public AsaasGatewayClient(IOptions<GatewayConfig> options)
        {
            _gatewayConfig = options.Value;
        }

        public async Task<CustomerRequest> CreateCustomer(CustomerRequest request)
        {
            var client = await PrepareClient(_gatewayConfig.Asaas?.CustomerEndpoint!);

            var content = new StringContent(JsonConvert.SerializeObject(request));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            client.Message.Content = content;
            var response = await client.HttpClient.SendAsync(client.Message);

            var responseText = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<CustomerRequest>(responseText)!;
        }

        private async Task<(HttpClient HttpClient, HttpRequestMessage Message)>? PrepareClient(string endPoint)
        {
            var client = new HttpClient();
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, _gatewayConfig.Asaas?.BaseAddress! + endPoint!);
            requestMessage.Headers.Add("accept", "application/json");
            requestMessage.Headers.TryAddWithoutValidation("user-agent", "agendaPRAgente-web");
            requestMessage.Headers.Add("access_token", _gatewayConfig.Asaas?.AccessToken);
            requestMessage.Headers.TryAddWithoutValidation("content-type", "application/json");


            return (client, requestMessage);
        }

        public async Task<bool> CreateSubscription(SubscriptionRequest request)
        {
            var client = await PrepareClient(_gatewayConfig.Asaas?.PaymentEndpoint!);
            var content = new StringContent(JsonConvert.SerializeObject(request));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            client.Message.Content = content;
            var response = await client.HttpClient.SendAsync(client.Message);

            var responseText = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            return true;
        }
    }
}
