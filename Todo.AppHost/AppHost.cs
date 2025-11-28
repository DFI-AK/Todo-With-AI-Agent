var builder = DistributedApplication.CreateBuilder(args);

var parameters = builder.Configuration.GetSection("Foundary");
var databaseSection = builder.Configuration.GetSection("Databases");

var modelId = parameters["ModelId"] ?? throw new InvalidOperationException("No model id is founded in the appsettings");
var foundaryUrl = parameters["Url"] ?? throw new InvalidOperationException("No URL is founded in the appsettings");
var foundaryApiKey = parameters["API_Key"] ?? throw new InvalidOperationException("No API key is founded in the appsettings");

string databaseName = databaseSection["TodoDb"] ?? throw new InvalidOperationException("Database name is null or empty.");

var postgres = builder.AddPostgres("postgres")
    .WithHostPort(55432)
    .WithDataVolume("postgres_volume")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin();

var todoDb = postgres.AddDatabase(databaseName);

var todoApi = builder.AddProject<Projects.Todo_API>("todo-api")
    .WithHttpsEndpoint(5001, name: "public")
    .WithReference(todoDb)
    .WithEnvironment("Foundary:ModelId", modelId)
    .WithEnvironment("Foundary:Url", foundaryUrl)
    .WithEnvironment("Foundary:API_Key", foundaryApiKey)
    .WaitFor(todoDb);

builder.AddNpmApp("angular", "../Todo.ClientApp")
    .WithHttpEndpoint(env: "PORT", port: 4200)
    .WithReference(todoApi)
    .WaitFor(todoApi);

builder.Build().Run();
