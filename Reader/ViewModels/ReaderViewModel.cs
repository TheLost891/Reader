using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Reader.Models;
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
    public partial class ReaderViewModel : ObservableObject
    {
		private Book _book;
		private int _elementsInBook;
		
		public ObservableCollection<Chapter> Chapters { get; private set; }

		public ReaderViewModel(Book book)
		{
			_book = book;
			_book.LastOpened = DateTime.Now;
			Chapters = new(_book.GetChapters().Take(_book.Progress[1] + 4));

			var elInChapter = _book.GetChapters().Select(ch => ch.Count);
			_elementsInBook = elInChapter.Sum();
			//Debug.WriteLine($"rvm: {_elementsInBook}");

			OnRemainingItemsThresholdReached = new AsyncRelayCommand(
				execute: async () =>
				{
					await Task.Run(() =>
					{
						int offset = 6;
						foreach (var b in _book.GetChapters().Take(Chapters.Count..((_book.GetChapters().Count() - Chapters.Count) < offset ? _book.GetChapters().Count() : Chapters.Count + offset - 1)))
						{
							Chapters.Add(b);
						}
					});
				},
				canExecute: () =>
				{
					return _book.GetChapters().Count() != Chapters.Count;
				});
		}

		public string Title => _book.Title;

		public int[] Progress => _book.Progress;

		public int ElementsInBook
		{
			get
			{
				return _elementsInBook;
			}
		}

		public IAsyncRelayCommand OnRemainingItemsThresholdReached { private set; get; }

		public IAsyncRelayCommand OpenDetailsPage => new BookViewModel(_book).OpenDetailsPage;
		
		public void SaveProgress(int index)
		{
			int temp = 0;
			int chapterIndex = 0;
			int indexInChapter = 0;
			foreach (Chapter ch in Chapters)
			{
				temp += ch.Count;
				if (index < temp)
				{
					chapterIndex = Chapters.IndexOf(ch);
					temp -= ch.Count;
					indexInChapter = index - temp;
					break;
				}
			}
			Debug.WriteLine($"{indexInChapter}, {chapterIndex}");
			_book.Progress = [indexInChapter, chapterIndex];
		}
	}
}
