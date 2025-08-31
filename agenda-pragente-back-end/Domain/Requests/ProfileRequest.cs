using agendaPRAgente.Domain.Entities;

namespace agendaPRAgente.Domain.Requests
{
    public class ProfileRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public ProfileAddress? Address { get; set; }
        public string? Waba_name { get; set; }
        public string? Business_name { get; set; }
        public string? DisplayName { get; set; }
        public string? Category { get; set; }
        public string? About { get; set; }
        public string? Website { get; set; }
        public WabaProfileDetails? WabaDetails { get; set; }
        public string ContactNumber { get; set; }
        public string? ContactNumberStatus { get; set; } = "VERIFIED";
        public string DocumentNumber { get; set; }
    }

    public class ProfileAddress
    {
        public string? Street { get; set; }
        public string? District { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
    }

    public class WabaProfileDetails
    {
        public string? Phone_Number_Id { get; set; }
        public string? Waba_Id { get; set; }
        public string? GreetingImageId { get; set; }
        public string? GreetingCustomMessage { get; set; }
    }

}
