using Reader.Models;
using Reader.ViewModels;
using System.Diagnostics;

namespace Reader
{
    public partial class App : Application
    {
		public static LibraryViewModel? MainViewModel { get; private set; }

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
			MainViewModel = new();

			window.Created += async (s, e) =>
			{
				JsonSaveManager<IEnumerable<Book>> loader = new("library.json");
				await loader.LoadAsync().ContinueWith(async loadedBooks =>
				{
					Library library = Library.GetInstance();
					if (loadedBooks.Result is not null)
						library.Books = loadedBooks.Result;
				});

				List<Task> initTasks = new();
				foreach (Book book in Library.GetInstance().Books)
				{
					initTasks.Add(book.InitAsync());
					//Debug.WriteLine(book.Path);
				}

				await Task.WhenAll(initTasks);
				MainViewModel?.RefreshBooks(Library.GetInstance().Books);
			};

			/*window.Created += async (s, e) =>
			{
				await Library.GetInstance().AddBookAsync(@"C:\Users\Ilya\Downloads\sholox.fb2");
			};*/

			window.Activated += (s, e) =>
			{
				
			};

			window.Destroying += async (s, e) =>
			{
				JsonSaveManager<IEnumerable<Book>> saver = new("library.json");
				await saver.SaveAsync(Library.GetInstance().Books);
			};

			return window;
        }
	}
}