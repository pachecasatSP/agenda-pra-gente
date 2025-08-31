using agendaPRAgente.Domain.Entity;
using agendaPRAgente.Domain.Entity.Bases;

namespace agendaPRAgente.Domain.Entities;

public class Profile : EntityBase
{
    public string? Waba_Telephone { get; set; }
    public Address? Address { get; set; } = new Address();
    public string? Waba_Name { get; set; }
    public string? DisplayName { get; set; }
    public string? Business_name { get; set; }
    public string? Category { get; set; }
    public string? Website { get; set; }
    public string? About { get; set; }
    public ContactPhone ContactPhone { get; set; }
    public string? DocumentNumber { get; set; }

    public string? GatewayCustomerId { get;set; }

    public WabaDetails? WabaDetails { get; set; } = new WabaDetails();
    public ICollection<User> Users { get; set; } = new List<User>();

    public ICollection<Billing>? BillingHistory { get; set; }

}
