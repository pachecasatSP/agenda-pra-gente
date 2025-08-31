using agendaPRAgente.Domain.Abstractions;
using agendaPRAgente.Domain.Requests;
using agendaPRAgente.Infrastructure.ExternalServices.Meta.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace agendaPRAgente.Infrastructure.ExternalServices.MetaServices
{
    public class MetaServices : IMetaServices
    {
        private MetaServiceConfig _config;
        private IProfileRepository _profileRepository;

        public MetaServices(IOptions<MetaServiceConfig> options,
                            IProfileRepository profileRepository)
        {
            _config = options.Value;
            _profileRepository = profileRepository;
        }

        public async Task<OnboardingResponse> ExchangeToken(string authCode)
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_config.BaseAddress!);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config.Token);

            var request = new
            {
                AuthCode = authCode,
            };

            var response = await httpClient.PostAsync("/customer/exchangetoken", new StringContent(JsonConvert.SerializeObject(request),
                                                                                    Encoding.UTF8, "application/json"));

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseText);

            var result = JsonConvert.DeserializeObject<OnboardingResponse>(responseText);
            return result;

        }

        public async Task RegisterAccount(string phoneNumberId)
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_config.BaseAddress!);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config.Token);

            var response = await httpClient.PostAsync($"/customer/{phoneNumberId}/register", null);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseText);

        }

        public async Task<string> SendVerificationMessage(string phone)
        {
            using var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(_config.BaseAddress!);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config.Token);

            var request = new SendMessageRequest
            {
                NumeroDestino = $"55{phone}",
            };

            var response = await httpClient.PostAsync(_config.VerificationMessageEndpoint,
                                                       new StringContent(JsonConvert.SerializeObject(request),
                                                                         Encoding.UTF8, "application/json"));

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseText);

            var result = JsonConvert.DeserializeObject<SendMessageResponse>(responseText);

            await _profileRepository.SaveValidationCode(result?.Mensagem, phone);

            var bytes = Encoding.UTF8.GetBytes(result?.Mensagem!);

            return System.Convert.ToBase64String(bytes);

        }
    }
}
