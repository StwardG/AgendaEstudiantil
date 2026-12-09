using System;
using System.Threading.Tasks;
using AgendaEstudiantil.Servicios;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    // Muestra las respuestas de la API REST tal como llegan: código HTTP, tiempo y JSON
    public partial class ApiPage : ContentPage
    {
        public ApiPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            LabelUrl.Text = App.Api.UrlBase;
            await ConsultarAsync("api/estado");
        }

        private async void OnEndpointClicked(object sender, EventArgs e)
        {
            await ConsultarAsync((string)((Button)sender).CommandParameter);
        }

        private async Task ConsultarAsync(string ruta)
        {
            LabelPeticion.Text = "GET /" + ruta;
            LabelCodigo.Text = "...";
            ChipCodigo.BackgroundColor = Color.Gray;
            LabelCuerpo.Text = "Consultando...";

            try
            {
                RespuestaApi respuesta = await App.Api.ConsultarAsync(ruta);
                bool correcta = respuesta.Codigo >= 200 && respuesta.Codigo < 300;

                LabelCodigo.Text = respuesta.Codigo + " " + respuesta.Estado + " · " + respuesta.Milisegundos + " ms";
                ChipCodigo.BackgroundColor = correcta ? Color.FromHex("#2E9D63") : Color.FromHex("#D64545");
                LabelCuerpo.Text = respuesta.Cuerpo;

                LabelConexion.Text = correcta ? "Conectado" : "Error " + respuesta.Codigo;
                LabelConexion.TextColor = correcta ? Color.FromHex("#2E9D63") : Color.FromHex("#D64545");
            }
            catch (Exception ex)
            {
                LabelCodigo.Text = "Sin respuesta";
                ChipCodigo.BackgroundColor = Color.FromHex("#D64545");
                LabelCuerpo.Text = ex.Message;
                LabelConexion.Text = "Sin conexión";
                LabelConexion.TextColor = Color.FromHex("#D64545");
            }
        }
    }
}
