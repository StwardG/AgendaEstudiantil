using System.ComponentModel.DataAnnotations;

namespace AgendaApi.Models;

// Tarea de una materia. Es la misma estructura que usa la app Xamarin.
public class Tarea
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Titulo { get; set; } = "";

    [Required, StringLength(60)]
    public string Materia { get; set; } = "";

    public string? Descripcion { get; set; }

    public DateTime FechaEntrega { get; set; }

    [RegularExpression("Alta|Media|Baja", ErrorMessage = "La prioridad debe ser Alta, Media o Baja.")]
    public string Prioridad { get; set; } = "Media";

    public bool Completada { get; set; }
}
