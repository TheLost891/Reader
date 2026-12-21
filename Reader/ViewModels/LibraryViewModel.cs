using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reader.Models;
using Reader.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Reader.ViewModels
{
    public class LibraryViewModel : ObservableObject
    {
		public ObservableCollection<BookViewModel> Books { get; set; }

		public LibraryViewModel()
		{
			Books = [];

			OpenReaderPage = new AsyncRelayCommand(
				execute: async () =>
				{
					if (SelectedBook is not null)
					{
						var navParameter = new Dictionary<string, object>
						{
							{"Book", new ReaderViewModel(SelectedBook.BookSource)}
						};
						SelectedBook = null;
						await Shell.Current.GoToAsync("reader", navParameter);
					}					
				});
			
			OpenBookPicker = new AsyncRelayCommand(
				execute: async () =>
				{
					var resultList = await FilePicker.PickMultipleAsync(new PickOptions { PickerTitle = "Выберите книгу" });
					if (resultList is not null)
					{
						var lib = Library.GetInstance();
						foreach (var result in resultList)
						{
							await lib.AddBookAsync(result.FullPath);
						}
						RefreshBooks(lib.Books);
					}
				});
		}

		public void RefreshBooks(IEnumerable<Book> newBooks)
		{			
			Books.Clear();
			foreach (var b in newBooks)
			{
				Books.Add(new BookViewModel(b));
			}
			//Debug.WriteLine(newBooks.Count());			
		}

		private BookViewModel? _selectedBook;

		public BookViewModel? SelectedBook
		{
			get => _selectedBook;
			set => SetProperty(ref _selectedBook, value);
		}

		public IAsyncRelayCommand OpenReaderPage { private set; get; }
		public IAsyncRelayCommand OpenBookPicker { private set; get; }
	}
}
