using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reader.Models
{
    public class Library
    {
		static private Library? _instance = null;
		private List<Book> _bookList = [];

		private Library()
		{
			
		}

		public static Library GetInstance()
		{
			if (_instance is null)
			{
				_instance = new Library();
			}

			return _instance;
		}

		public void DeleteBook(Book b)
		{
			_bookList.Remove(b);
		}

		async public Task AddBookAsync(string path)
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

		public IEnumerable<Book> Books
		{
			get => _bookList;
			set => _bookList = value.ToList();
		}

		public void GetFiles()
		{

		}

		//тут можно сохранение добавить, наверное (или стоит в функции жизненного цикла приложения добавить?)
/*		~Library()
		{

		}*/
	}
}
