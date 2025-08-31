using agendaPRAgente.Domain.Entities;
using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entity
{
    public class Billing : EntityBase 
    {
        public DateTime BillingDate { get; set; }
        public Profile Profile { get; set; }
        public PaymentPlan Plan { get; set; }
        public BillingStatus Status { get; set; }
    }
}
