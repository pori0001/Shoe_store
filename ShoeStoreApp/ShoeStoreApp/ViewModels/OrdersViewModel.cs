using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoeStoreApp.Service;
using ShoeStoreApp.Models;
using ShoeStoreApp.Views;

namespace ShoeStoreApp.ViewModels
{
    public class OrdersViewModel : BindableObject
    {
        private readonly DbService _db = new();
        private ObservableCollection<Order> _orders;
        private Order _selectedOrder;

        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set { _orders = value; OnPropertyChanged(); }
        }

        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                if (_selectedOrder != null) OnSelectOrder(_selectedOrder);
                OnPropertyChanged();
            }
        }

        public bool IsAdmin => AuthViewModel.CurrentUser?.IdRoleFk == 1;
    public Command LoadOrdersCommand { get; }
        public Command AddOrderCommand { get; }

        public OrdersViewModel()
        {
            LoadOrdersCommand = new Command(async () => await LoadOrders());
            AddOrderCommand = new Command(async () => await Shell.Current.GoToAsync("AddEditOrderPage"));
        }

        private async Task LoadOrders()
        {
            var data = await _db.GetOrdersAsync();
            Orders = new ObservableCollection<Order>(data);
        }

        private async void OnSelectOrder(Order order)
        {
            await Shell.Current.Navigation.PushAsync(new AddEditOrderPage(order));
            SelectedOrder = null;
        }
    }
}
