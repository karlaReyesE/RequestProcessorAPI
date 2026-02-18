var builder = WebApplication.CreateBuilder(args);

// Configurar Logging detallado
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Get settings section
var settings = new RequestProcessor.Objects.Settings();
builder.Configuration.GetSection("APISettings").Bind(settings);

// Registrar el objeto Settings como Singleton
builder.Services.AddSingleton(settings);

builder.Services.AddScoped<RequestProcessor.Business.RequestService>(serviceProvider =>
{
	return new RequestProcessor.Business.RequestService(settings);
});

var app = builder.Build();

// Log de inicio de aplicaci�n
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("=================================================");
logger.LogInformation("INICIANDO REQUEST PROCESSOR API");
logger.LogInformation("Entorno: {Environment}", app.Environment.EnvironmentName);
logger.LogInformation("=================================================");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    logger.LogInformation("Swagger habilitado en: /swagger");
}

app.UseHttpsRedirection();
app.MapControllers();

logger.LogInformation("API lista para recibir peticiones");
logger.LogInformation("=================================================");

app.Run();
