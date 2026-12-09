using System.Linq;
using AgendaEstudiantil.Data;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    // Muestra el contenido de las tablas tal como está guardado en SQLite
    public partial class BaseDatosPage : ContentPage
    {
        public BaseDatosPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            LabelArchivo.Text = BaseDatos.NombreArchivo;
            LabelRuta.Text = App.BaseDatos.Ruta;

            var tareas = (await App.BaseDatos.ObtenerTareasAsync()).OrderBy(t => t.Id).ToList();
            var materias = await App.BaseDatos.ObtenerMateriasAsync();

            LabelTituloTareas.Text = "Tabla Tarea (" + tareas.Count + " registros)";
            LabelTituloMaterias.Text = "Tabla Materia (" + materias.Count + " registros)";

            BindableLayout.SetItemsSource(FilasTareas, tareas);
            BindableLayout.SetItemsSource(FilasMaterias, materias);
        }
    }
}
