using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Globalization;
using System.IO;
using Microsoft.Maui.Controls;

namespace GestionEmpleados.Converters
{
    public class Base64ToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                // Retornar imagen por defecto
                return ImageSource.FromFile("user_placeholder.png");
            }

            try
            {
                string base64String = value.ToString();
                byte[] imageBytes = System.Convert.FromBase64String(base64String);

                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch (Exception ex)
            {
                // En caso de error, retornar imagen por defecto
                System.Diagnostics.Debug.WriteLine($"Error convirtiendo Base64 a imagen: {ex.Message}");
                return ImageSource.FromFile("user_placeholder.png");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
