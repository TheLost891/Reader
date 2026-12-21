using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reader.Models;

namespace Reader.ViewModels
{
    public partial class BookViewModel : ObservableObject
    {
		private Models.Book _book;

		public BookViewModel(Models.Book b)
		{
			_book = b;
			OpenDetailsPage = new AsyncRelayCommand(
				execute: async () =>
				{
					var navigationParameter = new ShellNavigationQueryParameters
					{
						{ "Book", this }
					};
					await Shell.Current.GoToAsync($"bookdetails", navigationParameter);
				},
				canExecute: () =>
				{
					return true;
				});
			DeleteBook = new Command(
				execute: () =>
				{
					var lib = Library.GetInstance();
					lib.DeleteBook(_book);
					App.MainViewModel?.RefreshBooks(lib.Books);
					Shell.Current.SendBackButtonPressed();
				});
		}

		public string Path
		{
			get => _book.Path;
		}

		public bool IsFinished
		{
			get => _book.IsFinished;
			set => SetProperty(_book.IsFinished, value, _book, (b, v) => b.IsFinished = v);
		}

		public string Rating
		{
			get => _book.Rating != 0 ? _book.Rating.ToString() : "";
			set
			{
				try
				{
					SetProperty<Models.Book, int>(_book.Rating, int.Parse(value), _book, (b, r) => b.Rating = r);
				}
				catch(Exception e)
				{

				}
			}
		}

		public string Added
		{
			get => _book.Added.ToString();
		}

		public string LastOpened
		{
			get => _book.LastOpened is not null ? _book.LastOpened.ToString()! : "";
		}

		public string Title
		{
			get => _book.Title is not null ? _book.Title : "";
		}

		public string Authors
		{
			get => string.Join(", ", _book.Authors);
		}

		public string Annotation
		{
			get => _book.Annotation is not null ? _book.Annotation : "";
		}

		public byte[]? Cover
		{
			get => _book.GetCoverInBytes();
		}

		public Models.Book BookSource => _book;

		public IAsyncRelayCommand OpenDetailsPage { private set; get; }
		public ICommand DeleteBook { private set; get; }
	}
}
