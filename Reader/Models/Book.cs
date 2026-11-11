using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Models
{
	abstract class Book(string path)
	{
		protected string _path = path;
		protected bool _isFinished = false;
		protected DateTime _added;
		protected DateTime? _lastOpened;

		abstract public string Title
		{
			get;
		}

		abstract public string Authors
		{
			get;
		}

		abstract public string Cover
		{
			get;
		}

		abstract public string Annotation
		{
			get;
		}

		abstract public string GetChapters();
	}
}
