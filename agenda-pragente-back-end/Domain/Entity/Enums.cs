namespace agendaPRAgente.Domain.Entity
{
    public enum BillingStatus
    {
        Pending = 1,
        PaymentProcessed ,
        Paid,
        Canceled,
        Overdue,
        Bonus
    }
}
