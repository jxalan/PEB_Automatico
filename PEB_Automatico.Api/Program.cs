var builder = WebApplication.CreateBuilder(args);

// 0. CONFIGURAR KESTREL (Sin limite de tiempo para respuestas largas de IA)
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.KeepAliveTimeout      = TimeSpan.MaxValue;
    options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(30);
});

// 1. CONFIGURAR CORS (Permisos para la Web)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 2. REGISTRAR SERVICIOS
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddHttpClient("ollama", client =>
{
    client.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddSingleton<PEB_Automatico.Api.Services.HistorialPEBService>();
builder.Services.AddSingleton<PEB_Automatico.Api.Services.ColaPEBService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<PEB_Automatico.Api.Services.ColaPEBService>());

var app = builder.Build();

// 3. CONFIGURAR EL PIPELINE (El orden importa)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ACTIVAR CORS (Debe ir antes de UseAuthorization)
app.UseCors();

app.UseAuthorization();
app.MapControllers();
app.MapHub<PEB_Automatico.Api.Hubs.PEBHub>("/hubs/peb");

app.Run();