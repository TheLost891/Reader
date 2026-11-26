
using Reader.ViewModels;

namespace Reader.Views;

public partial class BookDetailPage : ContentPage, IQueryAttributable
{
	public BookDetailPage()
	{
		InitializeComponent();		
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		BindingContext = query["Book"] as BookViewModel;
	}
}