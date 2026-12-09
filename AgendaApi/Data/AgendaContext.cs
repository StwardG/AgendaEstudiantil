using AgendaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaApi.Data;

// Contexto de Entity Framework Core: cada DbSet es una tabla de agenda_api.db
public class AgendaContext(DbContextOptions<AgendaContext> opciones) : DbContext(opciones)
{
    public DbSet<Tarea> Tareas => Set<Tarea>();
    public DbSet<Materia> Materias => Set<Materia>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Materia>().HasIndex(m => m.Nombre).IsUnique();
    }

    // Datos iniciales para que la API no arranque vacía
    public static void Sembrar(AgendaContext db)
    {
        if (!db.Materias.Any())
        {
            db.Materias.AddRange(
                new Materia { Nombre = "Programación IV", Profesor = "Ing. Pérez" },
                new Materia { Nombre = "Base de Datos II", Profesor = "Ing. Rodríguez" },
                new Materia { Nombre = "Ingeniería de Software", Profesor = "Lic. Martínez" },
                new Materia { Nombre = "Redes de Computadoras", Profesor = "Ing. Santos" },
                new Materia { Nombre = "Matemática Discreta", Profesor = "Lic. Gómez" });
        }

        if (!db.Tareas.Any())
        {
            var hoy = DateTime.Today;
            db.Tareas.AddRange(
                new Tarea
                {
                    Titulo = "Consumir una API REST",
                    Materia = "Programación IV",
                    Descripcion = "Crear una API propia y consumirla desde la app Xamarin.",
                    FechaEntrega = hoy.AddDays(4),
                    Prioridad = "Alta"
                },
                new Tarea
                {
                    Titulo = "Normalización hasta 3FN",
                    Materia = "Base de Datos II",
                    Descripcion = "Ejercicios del capítulo 7.",
                    FechaEntrega = hoy.AddDays(6),
                    Prioridad = "Media"
                },
                new Tarea
                {
                    Titulo = "Proyecto Xamarin: base de datos",
                    Materia = "Programación IV",
                    Descripcion = "Conectar el proyecto a SQLite.",
                    FechaEntrega = hoy.AddDays(-1),
                    Prioridad = "Alta",
                    Completada = true
                },
                new Tarea
                {
                    Titulo = "Configurar VLAN en Packet Tracer",
                    Materia = "Redes de Computadoras",
                    Descripcion = "Práctica de laboratorio 4.",
                    FechaEntrega = hoy.AddDays(9),
                    Prioridad = "Baja"
                });
        }

        db.SaveChanges();
    }
}
