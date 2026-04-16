using Microsoft.Maui.Graphics;

namespace CollectionsManager.Views;

public partial class EditCollectionPage : ContentPage
{
	public EditCollectionPage()
	{
		InitializeComponent();
	}

    private void typePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
		setEnumEntry.IsEnabled = typePicker.SelectedIndex == 2;
		setEnumEntry.BackgroundColor = typePicker.SelectedIndex == 2 ? Colors.Green : Colors.LightGray;
        setEnumEntry.PlaceholderColor = typePicker.SelectedIndex == 2 ? Colors.LightGray : Colors.Gray;
    }
}