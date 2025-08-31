namespace agendaPRAgente.Domain.Entities;

public class WabaDetails
{
    public Guid Id { get; set; }
    public Profile? Profile { get; set; }
    public Guid ProfileId { get; set; }
    public string? Phone_Number_Id { get; set; }
    public string? Waba_Id { get; set; }
    public string? GreetingImageId { get; set; }
    public string? GreetingCustomMessage { get; set; }
}
