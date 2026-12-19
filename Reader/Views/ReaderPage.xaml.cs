
using Reader.ViewModels;

namespace Reader.Views;

public partial class ReaderPage : ContentPage, IQueryAttributable
{
	public ReaderPage()
	{
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		BindingContext = query["Book"] as ReaderViewModel;
	}
}