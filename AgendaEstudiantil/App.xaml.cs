using AgendaEstudiantil.Data;
using AgendaEstudiantil.Servicios;
using AgendaEstudiantil.Views;
using Xamarin.Forms;

namespace AgendaEstudiantil
{
    public partial class App : Application
    {
        private static BaseDatos baseDatos;
        private static ApiServicio api;

        // Una sola conexión a la base de datos para toda la aplicación
        public static BaseDatos BaseDatos => baseDatos ?? (baseDatos = new BaseDatos());

        // Cliente de la API REST; se vuelve a crear si cambia la URL en el perfil
        public static ApiServicio Api
        {
            get
            {
                string url = Configuracion.UrlApi;
                if (api == null || api.UrlBase != url.TrimEnd('/') + "/")
                    api = new ApiServicio(url);
                return api;
            }
        }

        // Origen de datos que usan las vistas: la API REST o la base de datos local
        public static IRepositorio Repositorio => Configuracion.UsarApi ? (IRepositorio)Api : BaseDatos;

        public App()
        {
            InitializeComponent();

            // La aplicación arranca en la vista de inicio de sesión
            MainPage = new LoginPage();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
