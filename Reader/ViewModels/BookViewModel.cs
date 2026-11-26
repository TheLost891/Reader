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
		private readonly Models.Book book;

		public BookViewModel(Models.Book b)
		{
			book = b;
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
			get => book.Path;
		}

		public bool IsFinished
		{
			get => book.IsFinished;
			set => SetProperty(book.IsFinished, value, book, (b, v) => b.IsFinished = v);
		}

		public string Rating
		{
			get => book.Rating != 0 ? $"{book.Rating}/10" : "";
			set => SetProperty<Models.Book, int>(book.Rating, int.Parse(value), book, (b, r) => b.Rating = r);
		}

		public string Added
		{
			get => book.Added.ToString();
		}

		public string LastOpened
		{
			get => book.LastOpened is not null ? book.LastOpened.ToString()! : "";
		}

		public string Title
		{
			get => book.Title is not null ? book.Title : "";
		}

		public string Authors
		{
			get => string.Join(", ", book.Authors);
		}

		public string Annotation
		{
			get => book.Annotation is not null ? book.Annotation : "";
		}

		public byte[]? Cover
		{
			get => book.GetCoverInBytes();
		}

		public ICommand OpenDetailsPage { private set; get; }
	}
}
