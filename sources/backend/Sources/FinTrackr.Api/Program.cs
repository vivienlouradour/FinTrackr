using FinTrackr.Api.Common;
using FinTrackr.Api.Transactions;
using FinTrackr.Application;
using FinTrackr.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddOpenApi()
    .ConfigureHttpJsonOptions(options =>
    {
        // Reject request bodies with missing properties instead of silently using default values
        options.SerializerOptions.RespectRequiredConstructorParameters = true;
    });

var app = builder.Build();

await app.MigrateDatabaseAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Map application endpoints
var api = app.MapGroup("/api")
    .AddEndpointFilter<DomainArgumentExceptionFilter>()
    .ProducesProblem(StatusCodes.Status400BadRequest);

api.MapTransactionsEndpoints();

app.Run();
