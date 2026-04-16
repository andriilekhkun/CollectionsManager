using CollectionsManager.ViewModels;
using System.Collections.ObjectModel;

namespace CollectionsManager.Views;

public partial class StatsPage : ContentPage
{
	public StatsPage(ObservableCollection<ItemViewModel> items, string collectionName)
	{
		InitializeComponent();

		BindingContext = new StatsViewModel(items, collectionName);
	}
}