using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Converters
{
	internal class FormattedStringToVisibilityConverter : IValueConverter
	{
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			if (value is not null)
			{
				FormattedString str = (FormattedString)value;
				//Debug.WriteLine(str.Spans.Count);
				//Debug.WriteLine(str.Spans.Count != 0 ? Visibility.Visible : Visibility.Collapsed);
				return str.Spans.Count != 0;
			}

			return true;
		}

		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
