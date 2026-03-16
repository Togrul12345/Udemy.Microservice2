using Microservice.Payment;
using Microservice.Payment.Features.Payment;
using Microservice.Payment.Repositories;
using Microservice.Shared.Extensions;
using Microsoft.EntityFrameworkCore;
using Microservice.Bus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddVersioningExt();
builder.Services.CreateCommonServiceExt(typeof(PaymentAssembly));
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseInMemoryDatabase("PaymentDb");
});
builder.Services.AddAuthenticationAndAuthorizationExt(builder.Configuration);
builder.Services.AddCommonMassTransitExt(builder.Configuration);
var app = builder.Build();
app.CreatePaymentEndpoint(app.AddVersionSetExt());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();

app.Run();


