using Xamarin.Essentials;

namespace AgendaEstudiantil.Servicios
{
    // Ajustes que se guardan en el teléfono con Xamarin.Essentials.Preferences
    public static class Configuracion
    {
        // Con "adb reverse tcp:5080 tcp:5080" el teléfono llega a la API de la PC por 127.0.0.1.
        // En un emulador sería http://10.0.2.2:5080/ y en la red local, la IP de la PC.
        public const string UrlPorDefecto = "http://127.0.0.1:5080/";

        public static bool UsarApi
        {
            get => Preferences.Get(nameof(UsarApi), true);
            set => Preferences.Set(nameof(UsarApi), value);
        }

        public static string UrlApi
        {
            get => Preferences.Get(nameof(UrlApi), UrlPorDefecto);
            set => Preferences.Set(nameof(UrlApi), value);
        }
    }
}
