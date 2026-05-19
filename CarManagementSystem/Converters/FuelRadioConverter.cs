using System;
using System.Globalization;
using System.Windows.Data;

namespace CarManagementSystem.Converters
{
    public class FuelRadioConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked)
            {
                return parameter?.ToString() ?? string.Empty;
            }

            return Binding.DoNothing;
        }
    }
}
