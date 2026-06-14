using ABCPharmacy.Api.Extensions;
using ABCPharmacy.Application;
using ABCPharmacy.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddControllers();

builder.Services.AddApplication();

builder.Services.AddInfrastructure();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "ABC Pharmacy API";
});
var app = builder.Build();
app.UseGlobalExceptionHandling();
app.UseHttpsRedirection();

app.UseOpenApi();
app.UseSwaggerUi();
app.MapControllers();

app.Run();
