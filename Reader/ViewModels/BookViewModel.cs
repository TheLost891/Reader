using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Reader.ViewModels
{
    public partial class BookViewModel : ObservableObject
    {
		private Models.Book _book;

		public BookViewModel(Models.Book b)
		{
			_book = b;
			OpenDetailsPage = new Command(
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
			get => _book.Rating != 0 ? $"{_book.Rating}/10" : "";
			set => SetProperty<Models.Book, int>(_book.Rating, int.Parse(value), _book, (b, r) => b.Rating = r);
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

		public ICommand OpenDetailsPage { private set; get; }
	}
}
