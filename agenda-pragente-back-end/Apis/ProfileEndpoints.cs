using agendaPRAgente.Domain.Requests;
using agendaPRAgente.Domain.Services;
using agendaPRAgente.Infrastructure.ExternalServices.MetaServices;

namespace agendaPRAgente.Apis;

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/profile", async (IProfileService service, ProfileRequest request) =>
         {
             try
             {
                 await service.Create(request);
                 return Results.Ok(request);
             }
             catch (Exception ex)
             {
                 return Results.BadRequest(ex);
             }
         })
         .WithName("set-profile")
         .WithOpenApi();

        routes.MapGet("/api/profile/{id}", async (IProfileService service, Guid id) =>
        {
            try
            {
                var result = await service.Get(id);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex);
            }
        })
        .WithName("get-profile")
        .WithOpenApi();

        routes.MapGet("/api/profile/email/{email}", async (IProfileService service, string email) =>
        {
            try
            {
                var result = await service.GetByEmail(email);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex);
            }
        })
       .WithName("get-profile-email")
       .WithOpenApi();

        routes.MapPost("api/profile/verifynumber/{telephone}", async (IMetaServices service, string telephone) =>
        {
            try
            {
                var result = await service.SendVerificationMessage(telephone);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex);
            }
        })
        .WithName("verify-phone")
        .WithOpenApi();

        routes.MapPost("api/profile/validatecode", async (IProfileService service, ValidateCodeRequest request) =>
        {
            try
            {
                var result = await service.ValidateVerificationCode(request.Code!, request.Telephone!);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex);
            }
        })
        .WithName("validate-code")
        .WithOpenApi();

        routes.MapPost("api/profile/onboarding", async (IProfileService service, OnboardingRequest request) =>
        {
            try
            {
                var result = await service.Onboarding(request.AuthCode, request.PhoneNumberId);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex);
            }
        })
        .WithName("onboard-profile")
        .WithOpenApi();
    }
}