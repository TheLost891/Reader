using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Models
{
    class Library
    {
		static private Library? _instance = null;
		private List<Book> _bookList = [];

		private Library()
		{

		}

		static public Library GetInstance()
		{
			if (_instance is null)
			{
				_instance = new Library();
			}

			return _instance;
		}

		async public Task AddBook(string path)
		{
			if (File.Exists(path))
			{
				switch (path.Split('.').Last())
				{
					case "fb2":
						Fb2Book newBook = new(path);
						await newBook.InitAsync();
						_bookList.Add(newBook);
						break;
					default:
						throw new Exception("Unknown file type");
				}
			}
			else
			{
				throw new FileNotFoundException(path);
			}
		}
	}
}
