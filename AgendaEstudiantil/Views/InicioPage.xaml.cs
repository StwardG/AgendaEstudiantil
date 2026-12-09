using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AgendaEstudiantil.Models;
using AgendaEstudiantil.Servicios;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    public partial class InicioPage : ContentPage
    {
        private readonly ObservableCollection<Tarea> tareas = new ObservableCollection<Tarea>();

        // Último estado guardado de cada tarea. El CheckBox también avisa cuando la lista
        // lo dibuja; solo se envía un cambio si el valor es distinto del guardado.
        private readonly Dictionary<int, bool> estadoGuardado = new Dictionary<int, bool>();

        public InicioPage()
        {
            InitializeComponent();
            ListaTareas.ItemsSource = tareas;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var cultura = new CultureInfo("es-ES");
            string fecha = DateTime.Today.ToString("dddd, d 'de' MMMM", cultura);
            LabelSaludo.Text = "Hola, " + Datos.NombreUsuario.Split(' ')[0];
            LabelFecha.Text = char.ToUpper(fecha[0]) + fecha.Substring(1);

            if (Configuracion.UsarApi)
            {
                LabelOrigen.Text = "● Datos desde la API REST · " + new Uri(Configuracion.UrlApi).Authority;
                LabelOrigen.TextColor = Color.FromHex("#2E9D63");
            }
            else
            {
                LabelOrigen.Text = "● Datos desde SQLite local";
                LabelOrigen.TextColor = Color.FromHex("#2E6DA4");
            }

            await CargarTareasAsync();
        }

        // Pide las tareas al origen de datos (GET api/tareas o SELECT en SQLite) y las muestra
        private async Task CargarTareasAsync()
        {
            try
            {
                var lista = await App.Repositorio.ObtenerTareasAsync();
                tareas.Clear();
                estadoGuardado.Clear();
                foreach (var tarea in lista)
                {
                    estadoGuardado[tarea.Id] = tarea.Completada;
                    tareas.Add(tarea);
                }

                if (tareas.Count > 0)
                    ListaTareas.ScrollTo(0, position: ScrollToPosition.Start, animate: false);
            }
            catch (Exception ex)
            {
                await MostrarErrorAsync(ex);
            }
            finally
            {
                ActualizarResumen();
            }
        }

        private void ActualizarResumen()
        {
            LabelPendientes.Text = tareas.Count(t => !t.Completada).ToString();
            LabelCompletadas.Text = tareas.Count(t => t.Completada).ToString();
        }

        private Task MostrarErrorAsync(Exception ex)
        {
            string origen = App.Repositorio.Nombre;
            return DisplayAlert("Sin conexión",
                "No se pudo comunicar con " + origen + ".\n\n" + ex.Message +
                "\n\nRevisa que la API esté en ejecución o cambia el origen de datos en tu perfil.", "Aceptar");
        }

        private async void OnCompletadaCambiada(object sender, CheckedChangedEventArgs e)
        {
            if (!((sender as BindableObject)?.BindingContext is Tarea tarea))
                return;
            if (estadoGuardado.TryGetValue(tarea.Id, out bool guardado) && guardado == e.Value)
                return;

            try
            {
                // El CheckBox ya cambió la propiedad por el enlace; se envía el cambio (PUT o UPDATE)
                await App.Repositorio.GuardarTareaAsync(tarea);
                estadoGuardado[tarea.Id] = e.Value;
            }
            catch (Exception ex)
            {
                await MostrarErrorAsync(ex);
            }
            ActualizarResumen();
        }

        private async void OnEliminarInvoked(object sender, EventArgs e)
        {
            if (!((sender as SwipeItem)?.BindingContext is Tarea tarea))
                return;

            bool confirmar = await DisplayAlert("Eliminar tarea",
                "¿Deseas eliminar \"" + tarea.Titulo + "\"?", "Eliminar", "Cancelar");
            if (!confirmar)
                return;

            try
            {
                await App.Repositorio.EliminarTareaAsync(tarea);
                tareas.Remove(tarea);
                ActualizarResumen();
            }
            catch (Exception ex)
            {
                await MostrarErrorAsync(ex);
            }
        }

        private async void OnTareaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (!(e.CurrentSelection.FirstOrDefault() is Tarea tarea))
                return;

            ListaTareas.SelectedItem = null;

            await DisplayAlert(tarea.Titulo,
                tarea.Materia + "\n" + tarea.FechaTexto +
                "\nPrioridad: " + tarea.Prioridad +
                "\n\n" + tarea.Descripcion,
                "Cerrar");
        }

        private async void OnNuevaTareaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NuevaTareaPage());
        }

        private async void OnPerfilClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PerfilPage());
        }

        private async void OnRecursosClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MultimediaPage());
        }
    }
}
