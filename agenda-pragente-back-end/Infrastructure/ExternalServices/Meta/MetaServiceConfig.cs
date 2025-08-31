namespace agendaPRAgente.Infrastructure.ExternalServices.MetaServices
{
    public class MetaServiceConfig
    {
        public const string MetaServiceOptions = "MetaServiceOptions";

        public string? BaseAddress { get; set; }
        public string? VerificationMessageEndpoint { get; set; }
        public string? Token { get; set; }
    }
}
