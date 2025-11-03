using GestionEmpleados.Models;
using GestionEmpleados.Services;
using System.Text.RegularExpressions;

namespace GestionEmpleados.Pages
{
    public partial class AgregarEmpleadoPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private string _fotoBase64;

        public AgregarEmpleadoPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;

            // Establecer fecha actual por defecto
            fechaIngresoDatePicker.Date = DateTime.Now;
        }

        private async void OnSeleccionarFotoClicked(object sender, EventArgs e)
        {
            try
            {
                // Mostrar opciones: Cámara o Galería
                string action = await DisplayActionSheet(
                    "Selecciona una opción",
                    "Cancelar",
                    null,
                    "📸 Tomar Foto",
                    "🖼️ Elegir de Galería"
                );

                if (action == "📸 Tomar Foto")
                {
                    await TomarFotoAsync();
                }
                else if (action == "🖼️ Elegir de Galería")
                {
                    await SeleccionarDeGaleriaAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error: {ex.Message}", "OK");
            }
        }

        private async Task TomarFotoAsync()
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    var foto = await MediaPicker.Default.CapturePhotoAsync();

                    if (foto != null)
                    {
                        await ProcesarFotoAsync(foto);
                    }
                }
                else
                {
                    await DisplayAlert("No disponible", "La cámara no está disponible en este dispositivo", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo tomar la foto: {ex.Message}", "OK");
            }
        }

        private async Task SeleccionarDeGaleriaAsync()
        {
            try
            {
                var foto = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Selecciona una foto"
                });

                if (foto != null)
                {
                    await ProcesarFotoAsync(foto);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo cargar la foto: {ex.Message}", "OK");
            }
        }

        private async Task ProcesarFotoAsync(FileResult foto)
        {
            using var stream = await foto.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            byte[] imageBytes = memoryStream.ToArray();
            _fotoBase64 = Convert.ToBase64String(imageBytes);

            // Mostrar la imagen seleccionada
            fotoImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            // Validar campos
            if (!ValidarCampos())
                return;

            try
            {
                var empleado = new Empleado
                {
                    Nombre = nombreEntry.Text.Trim(),
                    Puesto = puestoEntry.Text.Trim(),
                    Correo = correoEntry.Text.Trim().ToLower(),
                    Fecha_ingreso = fechaIngresoDatePicker.Date,
                    Foto = _fotoBase64 ?? string.Empty
                };

                await _databaseService.SaveEmpleadoAsync(empleado);

                await DisplayAlert("✅ Éxito", "Empleado guardado correctamente", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo guardar el empleado: {ex.Message}", "OK");
            }
        }

        private bool ValidarCampos()
        {
            // Validar nombre
            if (string.IsNullOrWhiteSpace(nombreEntry.Text))
            {
                DisplayAlert("Validación", "El nombre es obligatorio", "OK");
                return false;
            }

            // Validar puesto
            if (string.IsNullOrWhiteSpace(puestoEntry.Text))
            {
                DisplayAlert("Validación", "El puesto es obligatorio", "OK");
                return false;
            }

            // Validar correo
            if (string.IsNullOrWhiteSpace(correoEntry.Text))
            {
                DisplayAlert("Validación", "El correo es obligatorio", "OK");
                return false;
            }

            // Validar formato de correo
            if (!EsCorreoValido(correoEntry.Text))
            {
                DisplayAlert("Validación", "El formato del correo no es válido", "OK");
                return false;
            }

            // Validar fecha de ingreso (no puede ser futura)
            if (fechaIngresoDatePicker.Date > DateTime.Now)
            {
                DisplayAlert("Validación", "La fecha de ingreso no puede ser futura", "OK");
                return false;
            }

            return true;
        }

        private bool EsCorreoValido(string correo)
        {
            // Expresión regular para validar correo
            string patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(correo, patron);
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Confirmar",
                "¿Deseas cancelar? Se perderán los datos ingresados.",
                "Sí",
                "No"
            );

            if (confirmar)
            {
                await Navigation.PopAsync();
            }
        }
    }
}