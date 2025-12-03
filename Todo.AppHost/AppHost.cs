var builder = DistributedApplication.CreateBuilder(args);

var parameters = builder.Configuration.GetSection("Foundary");
var databaseSection = builder.Configuration.GetSection("Databases");

var modelId = parameters["ModelId"] ?? throw new InvalidOperationException("No model id is founded in the appsettings");
var foundaryUrl = parameters["Url"] ?? throw new InvalidOperationException("No URL is founded in the appsettings");
var foundaryApiKey = parameters["API_Key"] ?? throw new InvalidOperationException("No API key is founded in the appsettings");

string databaseName = databaseSection["TodoDb"] ?? throw new InvalidOperationException("Todo Database name is null or empty.");
string authDatabaseName = databaseSection["AuthDb"] ?? throw new InvalidOperationException("Auth Database name is null or empty.");

var jwtSection = builder.Configuration.GetSection("JWT");

var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Issuer is null");
var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Audience is null");
var secretKey = jwtSection["SecretKey"] ?? throw new InvalidOperationException("Secret key is null");
var durationInMinutes = jwtSection["DurationInMinutes"] ?? throw new InvalidOperationException("Duration in minutes is null");
var authority = jwtSection["Authority"] ?? throw new InvalidOperationException("Authority is null");

var postgres = builder.AddPostgres("postgres")
    .WithHostPort(55432)
    .WithDataVolume("postgres_volume")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin();

var todoDb = postgres.AddDatabase(databaseName);
var authDb = postgres.AddDatabase(authDatabaseName);

var todoApi = builder.AddProject<Projects.Todo_API>("todo-api")
    .WithHttpsEndpoint(5001, name: "public")
    .WithReference(todoDb)
    .WithEnvironment("Foundary:ModelId", modelId)
    .WithEnvironment("Foundary:Url", foundaryUrl)
    .WithEnvironment("Foundary:API_Key", foundaryApiKey)
    .WithEnvironment("JWT:Issuer", issuer)
    .WithEnvironment("JWT:Audience", audience)
    .WithEnvironment("JWT:DurationInMinutes", durationInMinutes)
    .WithEnvironment("JWT:SecretKey", secretKey)
    .WithEnvironment("JWT:Authority", authority)
    .WaitFor(todoDb);


var authApi = builder.AddProject<Projects.Auth_API>("auth-api")
    .WithHttpsEndpoint(5002, name: "authentication")
    .WithEnvironment("JWT:Issuer", issuer)
    .WithEnvironment("JWT:Audience", audience)
    .WithEnvironment("JWT:DurationInMinutes", durationInMinutes)
    .WithEnvironment("JWT:SecretKey", secretKey)
    .WithEnvironment("JWT:Authority", authority)
    .WithReference(authDb)
    .WaitFor(authDb);

builder.AddNpmApp("angular", "../Todo.ClientApp")
    .WithHttpEndpoint(env: "PORT", port: 4200)
    .WithReference(todoApi)
    .WithReference(authApi)
    .WaitFor(todoApi)
    .WaitFor(authApi);

builder.Build().Run();
