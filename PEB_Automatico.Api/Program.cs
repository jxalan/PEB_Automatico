var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddControllers();
builder.Services.AddHttpClient("ollama", client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

app.Run();