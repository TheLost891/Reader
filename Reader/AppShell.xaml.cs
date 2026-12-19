using Reader.Views;

namespace Reader
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

			//Регистрация маршрутов
			Routing.RegisterRoute("bookdetails", typeof(BookDetailPage));
			Routing.RegisterRoute("reader", typeof(ReaderPage));
		}
    }
}
