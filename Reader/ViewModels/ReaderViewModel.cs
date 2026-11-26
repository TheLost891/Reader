using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.ViewModels
{
    public partial class ReaderViewModel : ObservableObject
    {
		private BookViewModel _currentBook;
		async Task P()
		{
			await Shell.Current.GoToAsync("Books");
		}
    }
}
