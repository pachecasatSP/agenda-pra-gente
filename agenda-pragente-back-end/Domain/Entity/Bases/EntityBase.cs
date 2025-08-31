namespace agendaPRAgente.Domain.Entity.Bases;

public class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; }
}
