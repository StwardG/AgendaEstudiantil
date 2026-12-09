using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AgendaEstudiantil.Models;
using SQLite;

namespace AgendaEstudiantil.Data
{
    // Acceso a la base de datos SQLite local (archivo agenda.db3 dentro del teléfono)
    public class BaseDatos : IRepositorio
    {
        public const string NombreArchivo = "agenda.db3";

        public string Nombre => "SQLite local";

        private const SQLiteOpenFlags Opciones =
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

        private readonly SQLiteAsyncConnection conexion;
        private bool inicializada;

        public string Ruta { get; }

        public BaseDatos()
        {
            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Ruta = Path.Combine(carpeta, NombreArchivo);
            conexion = new SQLiteAsyncConnection(Ruta, Opciones);
        }

        // Crea las tablas la primera vez y carga datos de ejemplo si están vacías
        private async Task InicializarAsync()
        {
            if (inicializada)
                return;

            await conexion.CreateTableAsync<Materia>();
            await conexion.CreateTableAsync<Tarea>();

            if (await conexion.Table<Materia>().CountAsync() == 0)
            {
                await conexion.InsertAllAsync(new[]
                {
                    new Materia { Nombre = "Programación IV", Profesor = "Ing. Pérez" },
                    new Materia { Nombre = "Base de Datos II", Profesor = "Ing. Rodríguez" },
                    new Materia { Nombre = "Ingeniería de Software", Profesor = "Lic. Martínez" },
                    new Materia { Nombre = "Redes de Computadoras", Profesor = "Ing. Santos" },
                    new Materia { Nombre = "Matemática Discreta", Profesor = "Lic. Gómez" }
                });
            }

            if (await conexion.Table<Tarea>().CountAsync() == 0)
            {
                await conexion.InsertAllAsync(new[]
                {
                    new Tarea
                    {
                        Titulo = "Proyecto Xamarin: base de datos",
                        Materia = "Programación IV",
                        Descripcion = "Conectar el proyecto a una base de datos SQLite.",
                        FechaEntrega = DateTime.Today.AddDays(3),
                        Prioridad = "Alta"
                    },
                    new Tarea
                    {
                        Titulo = "Diagrama entidad-relación",
                        Materia = "Base de Datos II",
                        Descripcion = "Modelo de la base de datos de la biblioteca.",
                        FechaEntrega = DateTime.Today.AddDays(5),
                        Prioridad = "Media"
                    },
                    new Tarea
                    {
                        Titulo = "Proyecto Xamarin: vistas",
                        Materia = "Programación IV",
                        Descripcion = "Crear un proyecto nuevo con vistas e interfaz de usuario.",
                        FechaEntrega = DateTime.Today.AddDays(-1),
                        Prioridad = "Alta",
                        Completada = true
                    },
                    new Tarea
                    {
                        Titulo = "Práctica de subredes",
                        Materia = "Redes de Computadoras",
                        Descripcion = "Ejercicios de VLSM del capítulo 6.",
                        FechaEntrega = DateTime.Today.AddDays(8),
                        Prioridad = "Baja"
                    }
                });
            }

            inicializada = true;
        }

        // ---------- Tabla Tarea ----------

        public async Task<List<Tarea>> ObtenerTareasAsync()
        {
            await InicializarAsync();
            return await conexion.Table<Tarea>()
                .OrderBy(t => t.Completada)
                .ThenBy(t => t.FechaEntrega)
                .ToListAsync();
        }

        public async Task<int> GuardarTareaAsync(Tarea tarea)
        {
            await InicializarAsync();
            return tarea.Id == 0
                ? await conexion.InsertAsync(tarea)
                : await conexion.UpdateAsync(tarea);
        }

        public async Task<int> EliminarTareaAsync(Tarea tarea)
        {
            await InicializarAsync();
            return await conexion.DeleteAsync(tarea);
        }

        public async Task<int> ContarTareasAsync(bool completadas)
        {
            await InicializarAsync();
            return await conexion.Table<Tarea>().Where(t => t.Completada == completadas).CountAsync();
        }

        // ---------- Tabla Materia ----------

        public async Task<List<Materia>> ObtenerMateriasAsync()
        {
            await InicializarAsync();
            return await conexion.Table<Materia>().OrderBy(m => m.Nombre).ToListAsync();
        }
    }
}
