using System;
using AgendaEstudiantil.Models;
using Xamarin.Forms;

namespace AgendaEstudiantil.Views
{
    public partial class NuevaTareaPage : ContentPage
    {
        public NuevaTareaPage()
        {
            InitializeComponent();

            PickerFecha.MinimumDate = DateTime.Today;
            PickerFecha.Date = DateTime.Today.AddDays(7);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Las opciones del Picker salen del origen de datos (GET api/materias o tabla Materia)
            if (PickerMateria.ItemsSource != null)
                return;
            try
            {
                PickerMateria.ItemsSource = await App.Repositorio.ObtenerMateriasAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Sin conexión", "No se pudieron cargar las materias.\n\n" + ex.Message, "Aceptar");
            }
        }

        private string PrioridadSeleccionada()
        {
            if (RadioAlta.IsChecked) return "Alta";
            if (RadioBaja.IsChecked) return "Baja";
            return "Media";
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryTitulo.Text))
            {
                await DisplayAlert("Falta información", "Escribe el título de la tarea.", "Aceptar");
                return;
            }

            if (PickerMateria.SelectedIndex < 0)
            {
                await DisplayAlert("Falta información", "Selecciona la materia.", "Aceptar");
                return;
            }

            var tarea = new Tarea
            {
                Titulo = EntryTitulo.Text.Trim(),
                Materia = ((Materia)PickerMateria.SelectedItem).Nombre,
                Descripcion = EditorDescripcion.Text ?? string.Empty,
                FechaEntrega = PickerFecha.Date,
                Prioridad = PrioridadSeleccionada()
            };

            // POST api/tareas (o INSERT en SQLite); InicioPage vuelve a leer los datos al aparecer
            try
            {
                await App.Repositorio.GuardarTareaAsync(tarea);
            }
            catch (Exception ex)
            {
                await DisplayAlert("No se guardó", "No se pudo guardar la tarea.\n\n" + ex.Message, "Aceptar");
                return;
            }

            await DisplayAlert("Tarea guardada", "\"" + tarea.Titulo + "\" se agregó a tu agenda.", "Aceptar");
            await Navigation.PopAsync();
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
