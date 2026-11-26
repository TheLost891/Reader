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

			window.Created += async (s, e) =>
			{
				JsonSaveManager<IEnumerable<Fb2Book>> loader = new("library.json");
				await loader.LoadAsync().ContinueWith(async loadedBooks =>
				{
					Library library = Library.GetInstance();
					if (loadedBooks.Result is not null)
						library.Books = loadedBooks.Result;
					
					foreach (Book book in library.Books)
					{
						await book.InitAsync();
					}

					MainViewModel?.RefreshBooks(library.Books);
				});
			};

			/*window.Created += async (s, e) =>
			{
				await Library.GetInstance().AddBookAsync(@"C:\Users\Ilya\Downloads\sholox.fb2");
			};
*/
			window.Activated += (s, e) =>
			{
				MainViewModel?.RefreshBooks(Library.GetInstance().Books);
			};

			window.Destroying += async (s, e) =>
			{
				JsonSaveManager<IEnumerable<Book>> saver = new("library.json");
				await saver.SaveAsync(Library.GetInstance().Books);
			};

			MainViewModel = new();

			return window;
        }
	}
}