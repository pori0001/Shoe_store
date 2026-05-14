using ShoeStoreApp.ViewModels;

namespace ShoeStoreApp;

public partial class MainPage : ContentPage
{
	private MainViewModel viewModel = new MainViewModel();
	public MainPage()
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
        viewModel.LoadProducts();
    }
}

