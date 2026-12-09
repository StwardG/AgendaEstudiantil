using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using SQLite;
using Xamarin.Forms;

namespace AgendaEstudiantil.Models
{
    // Representa una tarea o asignación de una materia.
    // Cada objeto es una fila de la tabla "Tarea" en la base de datos SQLite.
    [Table("Tarea")]
    public class Tarea : INotifyPropertyChanged
    {
        private bool completada;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLength(60)]
        public string Titulo { get; set; }

        [NotNull, MaxLength(60)]
        public string Materia { get; set; }

        public string Descripcion { get; set; }

        public DateTime FechaEntrega { get; set; }

        [MaxLength(10)]
        public string Prioridad { get; set; }

        public bool Completada
        {
            get => completada;
            set
            {
                if (completada == value)
                    return;
                completada = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Estado));
            }
        }

        // Propiedades calculadas que usa la interfaz (no se guardan en la tabla ni se envían a la API)
        [Ignore, JsonIgnore]
        public string FechaTexto => "Entrega: " + FechaEntrega.ToString("dd/MM/yyyy");

        [Ignore, JsonIgnore]
        public string Estado => Completada ? "Completada" : "Pendiente";

        // SQLite guarda los bool como entero: 1 = completada, 0 = pendiente
        [Ignore, JsonIgnore]
        public int CompletadaValor => Completada ? 1 : 0;

        [Ignore, JsonIgnore]
        public Color ColorPrioridad
        {
            get
            {
                switch (Prioridad)
                {
                    case "Alta": return Color.FromHex("#D64545");
                    case "Media": return Color.FromHex("#F5A623");
                    default: return Color.FromHex("#2E9D63");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string nombre = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }
    }
}
