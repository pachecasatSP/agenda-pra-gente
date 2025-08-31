using agendaPRAgente.Domain.Abstractions;
using agendaPRAgente.Domain.Entities;
using agendaPRAgente.Domain.Requests;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway.Asaas.Models;
using agendaPRAgente.Infrastructure.ExternalServices.MetaServices;
using Address = agendaPRAgente.Domain.Entities.Address;

namespace agendaPRAgente.Domain.Services
{
    public class ProfileService : IProfileService
    {
        private IProfileRepository _repository;
        private IGatewayClient _gatewayClient;
        private IMetaServices _metaServices;

        public ProfileService(IProfileRepository repository,
                               IGatewayClient gatewayClient,
                               IMetaServices metaServices)
        {
            _repository = repository;
            _gatewayClient = gatewayClient;
            _metaServices = metaServices;
        }

        public async Task<Profile> Get(Guid Id)
        {
            return await _repository.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Profile> GetByEmail(string email)
        {
            var entity = await _repository.GetUserByEmail(email);
            if (entity == null)
                return null;

            entity.Waba_Telephone = long.Parse(entity.Waba_Telephone!).ToString("(00) 00000-0000");
            
            return entity;
        }

        public async Task Create(ProfileRequest profile)
        {
            CustomerRequest gatewayCustomer = await SaveCustomerOnGateway(profile);

            if (gatewayCustomer is null)
                throw new ArgumentException("Não foi possível criar o customer no gateway.");

            var entity = new Profile()
            {
                About = profile.About,
                Address = new Address()
                {
                    City = profile.Address?.City,
                    District = profile.Address?.District,
                    State = profile.Address?.State,
                    Street = profile.Address?.Street
                },
                Business_name = profile.Business_name,
                Category = profile.Category,
                DisplayName = profile.DisplayName,
                Waba_Telephone = profile.Telephone,
                ContactPhone = new ContactPhone()
                {
                    Number = profile.ContactNumber,
                    Status = profile.ContactNumberStatus ?? "PENDING"
                },
                Waba_Name = profile.Waba_name,
                WabaDetails = new WabaDetails()
                {
                    GreetingCustomMessage = profile.WabaDetails.GreetingCustomMessage,
                    Phone_Number_Id = profile.WabaDetails.Phone_Number_Id,
                    GreetingImageId = profile.WabaDetails.GreetingImageId,
                    Waba_Id = profile.WabaDetails.Waba_Id
                },
                Website = profile.Website,
                Users = [new User() {
                      Email = profile?.Email!,
                      Name = profile?.Name!,
                      IsAdmin = true
                 }],
                DocumentNumber = profile.DocumentNumber,
                GatewayCustomerId = gatewayCustomer.Id
            };

            await _repository.AddAsync(entity);
        }

        private async Task<CustomerRequest> SaveCustomerOnGateway(ProfileRequest profile)
        {
            return await _gatewayClient.CreateCustomer(new CustomerRequest()
            {
                Company = profile.Business_name,
                CpfCnpj = profile.DocumentNumber.Replace(".", "").Replace("/", "").Replace("-", ""),
                Email = profile.Email,
                Name = profile.Name,
                MobilePhone = profile.ContactNumber
            });
        }

        public async Task<bool> ValidateVerificationCode(string code, string telephone)
        {
            var verificationCodeEntity = await _repository.GetVerificationCodeByTelephone(telephone);

            if (DateTime.Now.Subtract(verificationCodeEntity.CreatedAt) > TimeSpan.FromMinutes(90))
                return false;

            if (code != verificationCodeEntity.Code) return false;

            return true;
        }

        public async Task<string> Onboarding(string authCode, string phoneNumberId)
        {
            var response = await _metaServices.ExchangeToken(authCode);
            await _metaServices.RegisterAccount(phoneNumberId);

            return response.Token!;
        }
    }
}
