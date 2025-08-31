namespace agendaPRAgente.Domain.Entity.Bases
{
    public interface IDeactivatableEntity
    {
        public bool Active { get; set; }
        public DateTime InactiveFrom { get; set; }
    }
}
