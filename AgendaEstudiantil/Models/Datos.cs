namespace AgendaEstudiantil.Models
{
    // Datos fijos de la sesión. Las tareas y materias ahora viven en la base de datos.
    public static class Datos
    {
        public static string NombreUsuario { get; set; } = "Stward García";

        public static readonly string[] Prioridades = { "Alta", "Media", "Baja" };
    }
}
