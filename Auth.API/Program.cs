using Auth.API.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

string connectionString = builder.Configuration.GetConnectionString("AuthDb")
    ?? throw new InvalidOperationException("Authentication database connection string is missing.");

builder.AddApplicationService();
builder.AddInfrastructureService(connectionString);
builder.AddWebService();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

await app.AddSeedAsync();

app.UseHttpsRedirection();

app.UseCors("AllowedAccess");

app.UseExceptionHandler(_ => { });

app.MapEndpoints();

app.Run();