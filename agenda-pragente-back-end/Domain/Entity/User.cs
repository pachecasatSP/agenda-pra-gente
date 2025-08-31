using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entities;

public class User : EntityBase
{
    public string Email { get; set; }
    public string Name { get; set; }
    public bool IsAdmin { get; set; }

    public Profile Profile { get; set; }

    public Guid ProfileId { get; set; }

}