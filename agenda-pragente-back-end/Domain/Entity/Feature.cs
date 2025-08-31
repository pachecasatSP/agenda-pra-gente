using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entity
{
    public class Feature : EntityBase
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }

        public ICollection<PaymentPlan> PaymentPlans { get; set; }
    }
}