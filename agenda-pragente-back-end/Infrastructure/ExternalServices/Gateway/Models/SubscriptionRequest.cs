namespace agendaPRAgente.Infrastructure.ExternalServices.Gateway.Models
{
    public class SubscriptionRequest
    {
        public string Customer { get; set; }
        public string BillingType { get; set; } = "CREDIT_CARD";
        public string Cycle { get; set; } = "MONTHLY";
        public string Description { get; set; }
        public Fine Fine { get; set; }
        public Discount Discount { get; set; }
        public string NextDueDate { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
        public float Value { get; set; }
        public string? ExternalReference { get; set; }
        public Interest Interest { get; set; }
        public int MaxPayments { get; set; } = 12;

    }

    public class Fine
    {
        public string Type { get; set; } = "PERCENTAGE";
        public int Value { get; set; } = 5;
    }

    public class Discount
    {
        public int DueDateLimitDays { get; set; } = 5;
        public int Value { get; set; } = 10;
        public string Type { get; set; } = "PERCENTAGE";
    }

    public class Interest
    {
        public int Value { get; set; } = 10;
    }
}
