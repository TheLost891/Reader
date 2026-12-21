using Reader.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Reader.Models
{	
	[JsonDerivedType(typeof(Fb2Book), "fb2")]
	abstract public class Book(string path)
	{
		protected string _path = path;
		protected bool _isFinished = false;
		protected int _rating = 0;
		protected DateTime _added = DateTime.Now;
		protected DateTime? _lastOpened;
		protected Bookmark _progress = new();

		abstract public string? Title
		{
			get;
		}

		abstract public IEnumerable<string> Authors
		{
			get;
		}

		abstract public string? Annotation
		{
			get;
		}

		public DateTime? LastOpened
		{
			get => _lastOpened;
			set => _lastOpened = value;
		}

		public DateTime Added
		{
			get => _added;
			set => _added = value;
		}

		public int[] Progress
		{
			get => _progress.Position;
			set => _progress.Position = value;
		}

		public int Rating
		{
			get => _rating;
			set
			{
				if (value > 10 || value < 0)
				{
					throw new Exception("Incorrect value for rating: enter number from 0 to 10");
				}

				_rating = value;
			}
		}

		public bool IsFinished
		{
			get => _isFinished;
			set => _isFinished = value;
		}

		public string Path
		{
			get => _path;
		}

		abstract public IEnumerable<Chapter> GetChapters();
		abstract public byte[]? GetCoverInBytes();

		virtual async public Task InitAsync()
		{
			return;
		}
	}
}
