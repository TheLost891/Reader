using CommunityToolkit.Mvvm.ComponentModel;
using Reader.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.ViewModels
{
    public class LibraryViewModel : ObservableObject
    {
		public ObservableCollection<BookViewModel> Books { get; set; }

		public LibraryViewModel()
		{
			Books = [];
		}

		public void RefreshBooks(IEnumerable<Book> newBooks)
		{
			Books.Clear();			
			foreach (Book b in newBooks)
			{
				Books.Add(new BookViewModel(b));
			}
		}

		private BookViewModel _selectedBook;

		public BookViewModel SelectedBook
		{
			get => _selectedBook;
			set => SetProperty(ref _selectedBook, value);
		}
    }
}
