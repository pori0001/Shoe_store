using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoeStoreApp.Models;
using ShoeStoreApp.ViewModels;

namespace ShoeStoreApp.Views
{
    public partial class AddEditProductPage : ContentPage
    {
        public AddEditProductPage(Product product = null)
        {
            InitializeComponent();
            BindingContext = new AddEditProductPageViewModel(product);
        }
    }
}
