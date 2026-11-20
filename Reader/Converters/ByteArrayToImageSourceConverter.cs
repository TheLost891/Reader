using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Converters
{
    internal class ByteArrayToImageSourceConverter : IValueConverter
    {
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			ImageSource source = ImageSource.FromResource("dotnet_bot.png");
			if (value is not null)
			{
				byte[] imgBytes = (byte[])value;
				MemoryStream ms = new MemoryStream(imgBytes);
				source = ImageSource.FromStream(() => ms);
			}

			return source;
		}

		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
    }
}
