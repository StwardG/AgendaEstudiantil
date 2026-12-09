using System.Diagnostics;
using AgendaApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRouting(opciones => opciones.LowercaseUrls = true);
builder.Services.AddDbContext<AgendaContext>(opciones =>
    opciones.UseSqlite(builder.Configuration.GetConnectionString("Agenda")));

// Swagger: documentación y página para probar la API en /swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "AgendaApi",
    Version = "v1",
    Description = "API REST de la Agenda Estudiantil (Programación IV – UNICARIBE)"
}));

var app = builder.Build();

// Crea la base de datos y carga los datos iniciales la primera vez
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AgendaContext>();
    db.Database.EnsureCreated();
    AgendaContext.Sembrar(db);
}

// Registro en consola de cada petición: método, ruta, código de respuesta y cliente
app.Use(async (contexto, siguiente) =>
{
    var reloj = Stopwatch.StartNew();
    await siguiente();
    var peticion = contexto.Request;
    string cliente = peticion.Headers["X-Cliente"].FirstOrDefault()
                     ?? peticion.Headers.UserAgent.FirstOrDefault() ?? "-";
    Console.WriteLine($"{DateTime.Now:HH:mm:ss}  {peticion.Method,-6} {peticion.Path}{peticion.QueryString}" +
                      $"  ->  {contexto.Response.StatusCode}  ({reloj.ElapsedMilliseconds} ms)  [{cliente}]");
});

app.UseSwagger();
app.UseSwaggerUI();

// Estado del servicio: sirve para que la app compruebe la conexión
app.MapGet("/api/estado", async (AgendaContext db) => new EstadoApi(
        "AgendaApi", "1.0", DateTime.Now,
        await db.Tareas.CountAsync(), await db.Materias.CountAsync()))
    .WithTags("Estado");

app.MapControllers();

app.Run();

// Respuesta de GET /api/estado
record EstadoApi(string Servicio, string Version, DateTime Hora, int Tareas, int Materias);
