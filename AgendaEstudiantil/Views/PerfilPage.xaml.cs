using System;
using System.Linq;
using System.Threading.Tasks;
using AgendaEstudiantil.Models;
using AgendaEstudiantil.Servicios;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    public partial class PerfilPage : ContentPage
    {
        // Evita guardar los ajustes mientras se muestran los valores actuales
        private bool cargandoAjustes;

        public PerfilPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            string[] partes = Datos.NombreUsuario.Split(' ');
            LabelNombre.Text = Datos.NombreUsuario;
            LabelIniciales.Text = string.Concat(partes.Take(2).Select(p => p[0]));

            cargandoAjustes = true;
            SwitchApi.IsToggled = Configuracion.UsarApi;
            EntryUrlApi.Text = Configuracion.UrlApi;
            cargandoAjustes = false;

            await CargarContadoresAsync();
        }

        // Los contadores se consultan en el origen de datos activo
        private async Task CargarContadoresAsync()
        {
            try
            {
                var materias = await App.Repositorio.ObtenerMateriasAsync();
                LabelMaterias.Text = materias.Count.ToString();

                int hechas = await App.Repositorio.ContarTareasAsync(true);
                int total = hechas + await App.Repositorio.ContarTareasAsync(false);
                BarraProgreso.Progress = total == 0 ? 0 : (double)hechas / total;
                LabelProgreso.Text = hechas + " de " + total + " tareas completadas";
            }
            catch (Exception)
            {
                LabelMaterias.Text = "–";
                BarraProgreso.Progress = 0;
                LabelProgreso.Text = "Sin conexión con " + App.Repositorio.Nombre;
            }
        }

        private async void OnUsarApiToggled(object sender, ToggledEventArgs e)
        {
            if (cargandoAjustes)
                return;
            Configuracion.UsarApi = e.Value;
            await CargarContadoresAsync();
        }

        private async void OnUrlApiCompletada(object sender, EventArgs e)
        {
            string url = EntryUrlApi.Text?.Trim();
            if (!Uri.TryCreate(url, UriKind.Absolute, out _))
            {
                await DisplayAlert("URL no válida", "Escribe una dirección como http://192.168.1.10:5080/", "Aceptar");
                EntryUrlApi.Text = Configuracion.UrlApi;
                return;
            }
            Configuracion.UrlApi = url;
            await CargarContadoresAsync();
        }

        private async void OnVerApiClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ApiPage());
        }

        private void OnTamanoCambiado(object sender, ValueChangedEventArgs e)
        {
            LabelMuestra.FontSize = e.NewValue;
            LabelMuestra.Text = "Texto de ejemplo (" + e.NewValue + ")";
        }

        private async void OnVerBaseDatosClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BaseDatosPage());
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool salir = await DisplayAlert("Cerrar sesión", "¿Deseas salir de tu cuenta?", "Sí", "No");
            if (salir)
                Application.Current.MainPage = new LoginPage();
        }
    }
}
