using ShoeStoreApp.Views;
namespace ShoeStoreApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("OrderPage", typeof(Views.OrderPage));
            Routing.RegisterRoute("AddEditOrderPage", typeof(Views.AddEditOrderPage));
        }
    }
}
