using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoeStoreApp.Models;
using ShoeStoreApp.Service;

namespace ShoeStoreApp.ViewModels
{
    public class AddEditOrderViewModel : BindableObject
    {
        private Order _order;
        private DbService _db = new();
        
        public string _statusOrder { get; set; }
        public string StatusOrder
        {
            get => _statusOrder;
            set { _statusOrder = value; OnPropertyChanged(); }
        }

        private DateTime _orderDate = DateTime.Now;
        public DateTime OrderDate
        {
            get => _orderDate;
            set { _orderDate = value; OnPropertyChanged(); }
        }

        private DateTime _dateDelivery = DateTime.Now.AddDays(3);
        public DateTime DateDelivery
        {
            get => _dateDelivery;
            set { _dateDelivery = value; OnPropertyChanged(); }
        }

        private List<PickUpPoint> _points;
        public List<PickUpPoint> Points
        {
            get => _points;
            set { _points = value; OnPropertyChanged(); }
        }

        private PickUpPoint _selectedPoint;
        public PickUpPoint SelectedPoint
        {
            get => _selectedPoint;
            set { _selectedPoint = value; OnPropertyChanged(); }
        }

        public List<string> Statuses { get; } = new() { "Новый", "Завершен" };

        public bool IsEditMode => _order != null && _order.IdOrder != 0;

        public Command SaveCommand { get; }
        public Command DeleteCommand { get; }

        public AddEditOrderViewModel(Order order = null)
        {
            _order = order;
            SaveCommand = new Command(async () => await SaveAsync());
            DeleteCommand = new Command(async () => await DeleteAsync());
            _ = LoadInitialData();
        }

        private async Task LoadInitialData()
        {
            var pointsFromDb = await _db.GetPickUpPointsAsync();
            Points = pointsFromDb;

            if (_order != null)
            {
                StatusOrder = _order.StatusOrder;
                OrderDate = _order.OrderDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Now;
                DateDelivery = _order.DateDelivery?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Now;
                SelectedPoint = Points.FirstOrDefault(p => p.IdPickUpPoints.Equals(_order.IdPickUpPointFk));

            }
            OnPropertyChanged(nameof(StatusOrder));
            OnPropertyChanged(nameof(OrderDate));
            OnPropertyChanged(nameof(DateDelivery));
            OnPropertyChanged(nameof(SelectedPoint));
        }

        private async Task SaveAsync()
        {
            var o = _order ?? new Order();
            o.StatusOrder = StatusOrder;
            o.IdPickUpPointFk = SelectedPoint?.IdPickUpPoints ?? 0;
            o.IdUserFk = AuthViewModel.CurrentUser?.IdUser ?? 1;
            o.OrderDate = DateOnly.FromDateTime(OrderDate);
            o.DateDelivery = DateOnly.FromDateTime(DateDelivery);

            if (await _db.SaveOrderAsync(o))
                await Shell.Current.Navigation.PopAsync();
        }

        private async Task DeleteAsync()
        {
            if (IsEditMode && await _db.DeleteOrderAsync(_order.IdOrder))
                await Shell.Current.Navigation.PopAsync();
        }
    }
}
