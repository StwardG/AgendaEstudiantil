using SQLite;

namespace AgendaEstudiantil.Models
{
    // Fila de la tabla "Materia": las asignaturas del cuatrimestre
    [Table("Materia")]
    public class Materia
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, Unique, MaxLength(60)]
        public string Nombre { get; set; }

        [MaxLength(60)]
        public string Profesor { get; set; }

        public override string ToString() => Nombre;
    }
}
