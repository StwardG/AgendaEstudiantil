using System;
using Xamarin.CommunityToolkit.Core;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    // Reproduce el video tutorial y el audio de consejos con MediaElement (Xamarin Community Toolkit)
    public partial class MultimediaPage : ContentPage
    {
        // Archivos incluidos en Resources/raw del proyecto Android
        private const string ArchivoVideo = "ms-appx:///tutorial_agenda.mp4";
        private const string ArchivoAudio = "ms-appx:///consejos_estudio.mp3";

        private bool paginaVisible;
        private bool arrastrando;

        public MultimediaPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            paginaVisible = true;

            // Cada medio segundo se actualizan las barras de progreso y los tiempos
            Device.StartTimer(TimeSpan.FromMilliseconds(500), () =>
            {
                ActualizarReproductor(Video, SliderVideo, LabelPosVideo, LabelEstadoVideo);
                ActualizarReproductor(Audio, SliderAudio, LabelPosAudio, LabelEstadoAudio);
                return paginaVisible;
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            paginaVisible = false;
            if (Video.Source != null) Video.Pause();
            if (Audio.Source != null) Audio.Pause();
        }

        private void ActualizarReproductor(MediaElement medio, Slider barra, Label posicion, Label estado)
        {
            TimeSpan actual = medio.Source == null ? TimeSpan.Zero : medio.Position;
            if (!arrastrando)
                barra.Value = Math.Min(actual.TotalSeconds, barra.Maximum);
            posicion.Text = Formato(actual);
            estado.Text = medio.Source == null ? "Listo para reproducir" : TextoEstado(medio.CurrentState);
        }

        private static string Formato(TimeSpan tiempo) =>
            ((int)tiempo.TotalMinutes) + ":" + tiempo.Seconds.ToString("00");

        private static string TextoEstado(MediaElementState estado)
        {
            switch (estado)
            {
                case MediaElementState.Playing: return "Reproduciendo";
                case MediaElementState.Paused: return "En pausa";
                case MediaElementState.Stopped: return "Detenido";
                case MediaElementState.Opening:
                case MediaElementState.Buffering: return "Cargando…";
                default: return "Listo para reproducir";
            }
        }

        // Al abrir el archivo ya se conoce la duración: se ajusta el máximo de la barra
        private void OnVideoAbierto(object sender, EventArgs e) =>
            PrepararBarra(Video, SliderVideo, LabelDurVideo);

        private void OnAudioAbierto(object sender, EventArgs e) =>
            PrepararBarra(Audio, SliderAudio, LabelDurAudio);

        private static void PrepararBarra(MediaElement medio, Slider barra, Label duracion)
        {
            TimeSpan total = medio.Duration ?? TimeSpan.Zero;
            barra.Maximum = Math.Max(total.TotalSeconds, 1);
            duracion.Text = Formato(total);
        }

        // ---------- Video ----------

        private void OnVideoReproducirPausar(object sender, EventArgs e)
        {
            PortadaVideo.IsVisible = false;
            Alternar(Video, ArchivoVideo, BotonVideo, "▶  Reproducir", Audio, BotonAudio, "▶  Escuchar");
        }

        private void OnVideoDetener(object sender, EventArgs e)
        {
            if (Video.Source != null)
                Video.Stop();
            BotonVideo.Text = "▶  Reproducir";
        }

        private void OnVideoTerminado(object sender, EventArgs e)
        {
            BotonVideo.Text = "▶  Reproducir";
        }

        private void OnVideoBuscado(object sender, EventArgs e)
        {
            if (Video.Source != null)
                Video.Position = TimeSpan.FromSeconds(SliderVideo.Value);
            arrastrando = false;
        }

        // ---------- Audio ----------

        private void OnAudioReproducirPausar(object sender, EventArgs e) =>
            Alternar(Audio, ArchivoAudio, BotonAudio, "▶  Escuchar", Video, BotonVideo, "▶  Reproducir");

        private void OnAudioDetener(object sender, EventArgs e)
        {
            if (Audio.Source != null)
                Audio.Stop();
            BotonAudio.Text = "▶  Escuchar";
        }

        private void OnAudioTerminado(object sender, EventArgs e)
        {
            BotonAudio.Text = "▶  Escuchar";
        }

        private void OnAudioBuscado(object sender, EventArgs e)
        {
            if (Audio.Source != null)
                Audio.Position = TimeSpan.FromSeconds(SliderAudio.Value);
            arrastrando = false;
        }

        private void OnVolumenCambiado(object sender, ValueChangedEventArgs e)
        {
            Audio.Volume = e.NewValue;
        }

        // ---------- Comunes ----------

        // Reproduce o pausa un medio; si empieza a sonar, pausa el otro para que no se mezclen.
        // El archivo se carga la primera vez que se pulsa el botón: como AutoPlay es True,
        // empieza a reproducirse en cuanto termina de abrirse.
        private static void Alternar(MediaElement medio, string archivo, Button boton, string textoReproducir,
                                     MediaElement otro, Button botonOtro, string textoOtro)
        {
            if (medio.CurrentState == MediaElementState.Playing)
            {
                medio.Pause();
                boton.Text = textoReproducir;
                return;
            }

            if (otro.CurrentState == MediaElementState.Playing)
            {
                otro.Pause();
                botonOtro.Text = textoOtro;
            }

            if (medio.Source == null)
                medio.Source = MediaSource.FromUri(new Uri(archivo));
            else
                medio.Play();
            boton.Text = "❚❚  Pausar";
        }

        private void OnArrastreIniciado(object sender, EventArgs e)
        {
            arrastrando = true;
        }

        private async void OnMediaFallo(object sender, EventArgs e)
        {
            string recurso = sender == Video ? "el video" : "el audio";
            await DisplayAlert("No se pudo reproducir", "Hubo un problema al abrir " + recurso + ".", "Aceptar");
        }
    }
}
