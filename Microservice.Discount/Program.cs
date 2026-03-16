using Microservice.Discount;
using Microservice.Discount.Features.Discounts;
using Microservice.Discount.Options;
using Microservice.Discount.Repository;
using Microservice.Shared.Extensions;
using Microservice.Bus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddVersioningExt();
builder.Services.CreateCommonServiceExt(typeof(DiscountAssembly));
builder.Services.AddService();
builder.Services.ServiceExtension();
builder.Services.AddAuthenticationAndAuthorizationExt(builder.Configuration);
builder.Services.AddMassTransitExt(builder.Configuration);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
  
}

app.CreateDiscountGroupExt(app.AddVersionSetExt());
app.UseAuthentication();
app.UseAuthorization();
app.Run();


