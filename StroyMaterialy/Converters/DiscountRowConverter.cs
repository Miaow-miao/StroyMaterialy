using System;
using System.Globalization;
using System.Windows.Data;

namespace StroyMaterialy.Converters
{
    public class DiscountRowConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int discount;
            if (value != null && int.TryParse(value.ToString(), out discount))
            {
                return discount > 12;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
