using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Reader.ViewModels
{
    public partial class BookViewModel : ObservableObject
    {
		[ObservableProperty]
		private string _path;
		[ObservableProperty]
		private bool _isFinished;
		[ObservableProperty]
		private int? _rating;
		[ObservableProperty]
		private DateTime _added;
		[ObservableProperty]
		private DateTime? _lastOpened;

		[ObservableProperty]
		private string? _title;
		[ObservableProperty]
		private string? _authors;
		[ObservableProperty]
		private string? _annotation;
		[ObservableProperty]
		private byte[]? _cover;

		public BookViewModel(Models.Book book)
		{
			_path = book.Path;
			_isFinished = book.IsFinished;
			_rating = book.Rating;
			_added = book.Added;
			_lastOpened = book.LastOpened;

			_title = book.Title;
			_authors = book.Authors;
			_annotation = book.Annotation;
			_cover = book.GetCoverInBytes();
		}
	}
}
