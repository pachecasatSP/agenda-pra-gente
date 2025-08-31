namespace agendaPRAgente.Infrastructure.ExternalServices.Gateway.Asaas.Models
{
    public class CustomerRequest
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? CpfCnpj { get; set; }
        public string? Email { get; set; }
        public string? MobilePhone { get; set; }
        public string? Company { get; set; }
    }
}
