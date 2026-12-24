using System.Reflection;
using System.Text.Json.Serialization;
using FinTrackr.Api.Accounts;
using FinTrackr.Api.Filters;
using FinTrackr.Api.Transactions;
using FinTrackr.Application;
using FinTrackr.Infrastructure;
using Microsoft.AspNetCore.HttpLogging;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddOpenApi()
    .AddProblemDetails()
    .AddHttpLogging(options =>
    {
        // Leave out bodies, headers and query strings: they can hold financial data
        options.LoggingFields = HttpLoggingFields.RequestMethod
            | HttpLoggingFields.RequestPath
            | HttpLoggingFields.ResponseStatusCode
            | HttpLoggingFields.Duration;
        options.CombineLogs = true;
    })
    .ConfigureHttpJsonOptions(options =>
    {
        // Reject request bodies with missing properties instead of silently using default values
        options.SerializerOptions.RespectRequiredConstructorParameters = true;

        // Accept numbers only as JSON numbers: otherwise the OpenAPI document describes them as "number or text"
        options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;

        // Expose enums as text
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });

var app = builder.Build();

// The build runs this file to generate the OpenAPI document: do not touch the database then
if (Assembly.GetEntryAssembly()?.GetName().Name != "GetDocument.Insider")
{
    await app.MigrateDatabaseAsync();
}

// Configure the HTTP request pipeline.
// Keep HTTP logging first, to log the final status code
app.UseHttpLogging();

if (app.Environment.IsDevelopment())
{
    // Already added by default, but before HTTP logging, which would then log unhandled exceptions with a 200 status code
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    // Log unhandled exceptions and return them as problem details
    app.UseExceptionHandler();
}

// Return error responses without a body as problem details
app.UseStatusCodePages();

// The webapp dev server calls the API over HTTP: a redirect would send the browser to another origin, which it blocks
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Map application endpoints
var api = app.MapGroup("/api")
    .AddEndpointFilter<DomainArgumentExceptionFilter>()
    .AddEndpointFilter<EntityNotFoundExceptionFilter>()
    .AddEndpointFilter<ConflictExceptionFilter>()
    .ProducesProblem(StatusCodes.Status400BadRequest);

api.MapAccountsEndpoints();
api.MapTransactionsEndpoints();

app.Run();
