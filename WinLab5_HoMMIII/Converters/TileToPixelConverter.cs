using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;

namespace WinLab5_HoMMIII.Converters
{
    public class TileToPixelConverter : IValueConverter
    {
        private const int TileSize = 40;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value * TileSize;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value / 40; 
        }
    }
}

