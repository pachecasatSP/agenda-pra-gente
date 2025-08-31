using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entity
{
    public class PaymentPlan : EntityBase, IDeactivatableEntity
    {
        public string Description { get; set; }
        public string Name { get; set; }
        public ICollection<Feature>? Features { get; set; }
        public decimal Price { get; set; }
        public bool Active { get; set; }
        public DateTime InactiveFrom { get; set; }
    }
}
