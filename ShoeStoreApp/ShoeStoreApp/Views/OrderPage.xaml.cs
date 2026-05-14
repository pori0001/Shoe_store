using ShoeStoreApp.ViewModels;


namespace ShoeStoreApp.Views;

public partial class OrderPage : ContentPage
{
    OrdersViewModel _viewModel;

    public OrderPage()
    {
        InitializeComponent();
        _viewModel = new OrdersViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadOrdersCommand.Execute(null);
    }
}