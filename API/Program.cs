using API.DTOs.Configuration;
using API.Middleware;
using Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables.
if (builder.Environment.IsDevelopment()) {
    Env.Load();
}

// Load configuration in the correct layered order.
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();


// Bind & validate strongly typed Postgres config.
builder.Services.Configure<PostgresOptions>(builder.Configuration.GetSection("Postgres"));
builder.Services.AddOptions<PostgresOptions>()
    .Bind(builder.Configuration.GetSection("Postgres"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Add EF Core using the options class.
builder.Services.AddDbContext<SubscriptionContext>((sp, options) => {
    var postgres = sp.GetRequiredService<
        Microsoft.Extensions.Options.IOptions<PostgresOptions>>().Value;

    options.UseNpgsql(postgres.ConnectionString);
});

// Register controllers, middleware, Swagger, etc.
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.SwaggerDoc("v1", new OpenApiInfo {
        Version = "v1",
        Title = "Subscriptions API"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Register global exception handler.
app.UseExceptionHandler();

// Add HTTPS redirection and authorization middleware.
app.UseHttpsRedirection();
app.UseAuthorization();

// Map controller routes.
app.MapControllers();

app.Run();
