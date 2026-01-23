using KutuphaneOtomasyon.Core.Models;
using System.Globalization;
using System;

namespace KutuphaneOtomasyon.MAUI.Converters
{
    public class NotTeslimEdildiConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TeslimDurumu durum)
            {
                
                return durum != TeslimDurumu.TeslimEdildi;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}