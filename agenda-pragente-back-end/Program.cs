using agendaPRAgente.Infrastructure.ExternalServices.Gateway;
using agendaPRAgente.Apis;
using agendaPRAgente.Domain.Abstractions;
using agendaPRAgente.Domain.Services;
using agendaPRAgente.Infrastructure;
using agendaPRAgente.Infrastructure.ExternalServices.Gateway;
using agendaPRAgente.Infrastructure.ExternalServices.MetaServices;
using agendaPRAgente.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

JsonConvert.DefaultSettings = () => new JsonSerializerSettings
{
    Formatting = Formatting.Indented,
    NullValueHandling = NullValueHandling.Ignore,
    DateFormatString = "dd-MM-yyyy",
    DefaultValueHandling = DefaultValueHandling.Ignore,
    MaxDepth = 3,
    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
    ContractResolver = new CamelCasePropertyNamesContractResolver()
};

var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

var configuration = new ConfigurationBuilder()
    .AddJsonFile($"appsettings.json", true, true)
    .AddJsonFile($"appsettings.{environmentName}.json", true, true)
    .AddEnvironmentVariables().Build();

builder.Services.Configure<GatewayConfig>(configuration.GetSection(GatewayConfig.GatewayOptions));
builder.Services.Configure<MetaServiceConfig>(configuration.GetSection(MetaServiceConfig.MetaServiceOptions));
builder.Services.Configure<JsonOptions>(options => options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddScoped<IMetaServices, MetaServices>();
builder.Services.AddScoped<IGatewayClient, AsaasGatewayClient>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileService, ProfileService>();

builder.Services.AddCors();
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AgendaPRAgenteContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultDB"));
    options.UseSnakeCaseNamingConvention();
}, ServiceLifetime.Scoped);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(opt =>
{
    opt.AllowAnyHeader();
    opt.AllowAnyMethod();
    opt.AllowAnyOrigin();
});

app.MapProfileEndpoints();

app.UseHttpsRedirection();

app.Run();
