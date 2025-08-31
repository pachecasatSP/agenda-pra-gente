using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entity
{
    public class VerificationCode : EntityBase
    {
        public string? Code { get; set; }
        public string? Telephone { get; set; }
    }
}
