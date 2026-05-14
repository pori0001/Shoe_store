using ShoeStoreApp.ViewModels;

namespace ShoeStoreApp.Views
{
    public partial class AuthPage : ContentPage
    {
        public AuthPage()
        {
            InitializeComponent();
            BindingContext = new AuthViewModel();
        }
    }
}
