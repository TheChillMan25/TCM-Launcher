using System.Globalization;
using System.Windows;
using System.Windows.Data;
using TCM_Launcher.Model.DB;
using TCML_Class_library;

namespace TCM_Launcher.Core.Utils.Converters
{
    public class StringEqualsToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null) return Visibility.Collapsed;
            if(Enum.TryParse<LoaderType>(value.ToString(), out var enumValue))
            {
                if(Enum.TryParse<LoaderType>(parameter.ToString(), out var enumParam))
                {
                    if (enumValue == enumParam) return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
