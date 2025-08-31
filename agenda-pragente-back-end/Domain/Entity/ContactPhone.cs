using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entities
{
    public class ContactPhone : EntityBase
    {
        public string? Number { get; set; }
        public string? Status { get; set; }
        public Profile Profile { get; set; }
        public Guid ProfileId { get; set; }
    }
}