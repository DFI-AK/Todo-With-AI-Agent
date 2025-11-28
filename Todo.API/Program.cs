using Scalar.AspNetCore;
using Todo.API.Endpoints;
using Todo.API.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();

string connectionString = builder.Configuration.GetConnectionString("TodoDb")
    ?? throw new InvalidOperationException("Failed to get the conneciton string");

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

app.UseAuthorization();

app.UseExceptionHandler(_ => { });

app.MapTodoEndpoints();

app.MapTodoItemEndpoints();

app.MapElectronEndpoints();

app.Run();
