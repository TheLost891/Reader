
using Microsoft.Maui.Controls.Internals;
using Reader.ViewModels;
using System.Diagnostics;

namespace Reader.Views;

public partial class ReaderPage : ContentPage, IQueryAttributable
{
	private int firstVisibleIndex = 0;

	public ReaderPage()
	{
		InitializeComponent();		
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		BindingContext = query["Book"] as ReaderViewModel;
	}

	private void ChaptersCollection_Scrolled(object sender, ItemsViewScrolledEventArgs e)
	{
		firstVisibleIndex = e.FirstVisibleItemIndex;
		//Debug.WriteLine("pr");
		//Debug.WriteLine((BindingContext as ReaderViewModel).ElementsInBook);
		ReadingProgressBar.Progress = Math.Clamp((e.LastVisibleItemIndex) / (double)(BindingContext as ReaderViewModel).ElementsInBook, 0, 1); ;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Dispatcher.DispatchDelayed(TimeSpan.FromMicroseconds(100), () =>
		{
			int[] progress = (BindingContext as ReaderViewModel).Progress;
			ChaptersCollection.ScrollTo(progress[0], progress[1], ScrollToPosition.Start, false);
		});
	}
	
	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		(BindingContext as ReaderViewModel).SaveProgress(firstVisibleIndex);
	}
}