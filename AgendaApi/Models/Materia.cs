using System.ComponentModel.DataAnnotations;

namespace AgendaApi.Models;

// Asignatura del cuatrimestre
public class Materia
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = "";

    [StringLength(60)]
    public string? Profesor { get; set; }
}
