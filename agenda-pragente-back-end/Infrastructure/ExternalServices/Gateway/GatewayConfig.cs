namespace agendaPRAgente.Infrastructure.ExternalServices.Gateway
{
    public class GatewayConfig
    {
        public const string GatewayOptions = "GatewayOptions";
        public AsaasConfig? Asaas { get; set; }
    }

    public class AsaasConfig
    {
        public string Environment { get; set; }
        public string AccessToken { get; set; }
        public string CustomerEndpoint { get; set; }
        public string PaymentEndpoint { get; set; }

        public string BaseAddress
        {
            get
            {
                return Environment == "sandbox"
                                                ? "https://sandbox.asaas.com/api/v3"
                                                : "https://api.asaas.com/v3";
            }
        }
    }
}
