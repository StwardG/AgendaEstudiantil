using System;
using AgendaEstudiantil.Models;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnIniciarSesionClicked(object sender, EventArgs e)
        {
            string usuario = EntryUsuario.Text?.Trim();
            string clave = EntryClave.Text;

            // Validación sencilla de los campos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                LabelError.Text = "Debes escribir tu usuario y tu contraseña.";
                LabelError.IsVisible = true;
                return;
            }

            if (clave.Length < 4)
            {
                LabelError.Text = "La contraseña debe tener al menos 4 caracteres.";
                LabelError.IsVisible = true;
                return;
            }

            LabelError.IsVisible = false;

            // Se reemplaza la página principal por una NavigationPage
            // para poder navegar entre las demás vistas
            Application.Current.MainPage = new NavigationPage(new InicioPage());
        }

        private async void OnRegistrarseTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Registro",
                "El registro de cuentas estará disponible en una próxima versión.", "Aceptar");
        }
    }
}
