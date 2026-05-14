using ShoeStoreApp.Models;
using ShoeStoreApp.ViewModels;

namespace ShoeStoreApp.Views;

public partial class AddEditOrderPage : ContentPage
{
	public AddEditOrderPage(Order order = null)
	{
		InitializeComponent();
		BindingContext = new AddEditOrderViewModel(order);
	}
}