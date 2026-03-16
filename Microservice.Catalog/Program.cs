using MediatR;
using Microservice.Bus;
using Microservice.Catalog;
using Microservice.Catalog.Categories;
using Microservice.Catalog.Courses;
using Microservice.Catalog.Options;
using Microservice.Catalog.Repository;
using Microservice.Shared.Extensions;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddService();
builder.Services.CreateCommonServiceExt(typeof(CatalogAssembly));
builder.Services.ServiceExtension();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddVersioningExt();
builder.Services.AddAuthenticationAndAuthorizationExt(builder.Configuration);
builder.Services.AddMassTransitExt(builder.Configuration);
var app = builder.Build();
app.SeedDataExt().ContinueWith(a =>
{
    if (a.IsFaulted)
    {
        Console.WriteLine("Error seeding data: " + a.Exception?.GetBaseException().Message);
    }
    else
    {
        Console.WriteLine("Data seeding completed successfully.");
    }
});
app.CreateCategoryGroupExt(app.AddVersionSetExt());
app.CreateCourseGroupExt(app.AddVersionSetExt());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.Run();


