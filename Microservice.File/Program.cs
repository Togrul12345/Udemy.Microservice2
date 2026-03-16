using Microservice.File;
using Microservice.File.Features;
using Microservice.Shared.Extensions;
using Microsoft.Extensions.FileProviders;
using Microservice.Bus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddVersioningExt();
builder.Services.CreateCommonServiceExt(typeof(FileAssembly));
builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));
builder.Services.AddAuthenticationAndAuthorizationExt(builder.Configuration);
builder.Services.AddMassTransitExt(builder.Configuration);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.FileGroupExt(app.AddVersionSetExt());
app.UseAuthentication();
app.UseAuthorization();

app.Run();


