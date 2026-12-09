using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaEstudiantil.Models;

namespace AgendaEstudiantil.Data
{
    // Operaciones que necesitan las vistas, sin importar de dónde vienen los datos.
    // La implementan BaseDatos (SQLite local) y ApiServicio (API REST).
    public interface IRepositorio
    {
        string Nombre { get; }

        Task<List<Tarea>> ObtenerTareasAsync();
        Task<int> GuardarTareaAsync(Tarea tarea);
        Task<int> EliminarTareaAsync(Tarea tarea);
        Task<int> ContarTareasAsync(bool completadas);
        Task<List<Materia>> ObtenerMateriasAsync();
    }
}
