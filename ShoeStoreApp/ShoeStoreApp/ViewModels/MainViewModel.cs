using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ShoeStoreApp.Models;
using ShoeStoreApp.Service;
using ShoeStoreApp.Views;

namespace ShoeStoreApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DbService _dbService;
        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (_selectedProduct != value)
                {
                    _selectedProduct = value;
                    OnPropertyChanged();

                    
                    if (_selectedProduct != null && IsAdmin)
                    {
                        _ = EditProductAsync(_selectedProduct);

                       
                        SelectedProduct = null;
                        OnPropertyChanged(nameof(SelectedProduct));
                    }
                }
            }
        }

        private string searchStr;
        public string SearchStr
        {
            get => searchStr;
            set
            {
                if (searchStr != value)
                {
                    searchStr = value;
                    OnPropertyChanged();
                    _ = LoadProducts();
                    
                }
            }
        }
        private bool isSortAscending = true;
        public bool IsSortAscending
        {
            get => isSortAscending;
            set 
            {
                if (isSortAscending != value)
                {
                    isSortAscending = value;
                    OnPropertyChanged();
                    if (value)
                    {
                        isSortDescending = false;
                        OnPropertyChanged(nameof(IsSortDescending));
                        _ = LoadProducts();
                    }
                }
             
             }
        }

        private bool isSortDescending = true;
        public bool IsSortDescending
        {
            get => isSortDescending;
            set
            {
                if (isSortDescending != value)
                {
                    isSortDescending = value;
                    OnPropertyChanged();
                    if (value)
                    {
                        isSortAscending = false;
                        OnPropertyChanged(nameof(IsSortAscending));
                        _ = LoadProducts();
                    }
                }

            }
        }
        public Command GoToOrdersCommand { get; }
        private ObservableCollection<Manufacturer> _manufacturerList;
        public ObservableCollection<Manufacturer> ManufacturerList
        {
            get => _manufacturerList;
            set
            {
                _manufacturerList = value;
                OnPropertyChanged();
            }
        }
        private Manufacturer _selectedManufacturer;
        public Manufacturer SelectedManufacturer
        {
            get => _selectedManufacturer;
            set
            {
                if (value != _selectedManufacturer)
                {
                    _selectedManufacturer = value;
                    OnPropertyChanged();
                    _ = LoadProducts();
                }
            }
        }
        public bool IsAdminOrManager
        {
            get
            {
                var user = AuthViewModel.CurrentUser;
                return user != null && (user.IdRoleFk == 1 || user.IdRoleFk == 2);
            }
        }
        public bool IsAdmin
        {
            get
            {
                var user = AuthViewModel.CurrentUser;
                return user != null && (user.IdRoleFk == 1);
            }
        }
        public string UserName 
        {
            get
            {
                if (AuthViewModel.CurrentUser == null)
                {
                    return "Гость";
                }
                var u = AuthViewModel.CurrentUser;
                return u.SecondName + " " + u.FirstName + " " + u.Surname;
            }
        }

        public string ActionButtonText
        {
            get
            {
                return "Выйти";
            }
        }

        public ObservableCollection<Product> Products { get; }
        public Command AddProductCommand { get; }
        public ICommand LoadProductsCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            _dbService = new DbService();
            Products = new ObservableCollection<Product>();
            AddProductCommand = new Command(async () => await AddNewProductAsync());
            LoadProductsCommand = new Command(async () => await LoadProducts());
            GoToOrdersCommand = new Command(async () => { await Shell.Current.GoToAsync("OrderPage"); });
            LogoutCommand = new Command(async () => 
            { 
                AuthViewModel.CurrentUser = null; 
                await Shell.Current.GoToAsync(".."); 
            });
            _ = LoadManufacturers();
            LoadProducts();
        }
        private async Task AddNewProductAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new AddEditProductPage());
        }
        private async Task EditProductAsync(Product product)
        {
            await Application.Current.MainPage.Navigation.PushAsync(new AddEditProductPage(product));
        }
        public async Task LoadProducts()
        {
            try
            {
                Products.Clear();
                var products = await _dbService.GetProductsAsync(SearchStr, SelectedManufacturer?.IdManufacturer, IsSortDescending);
                if (products != null)
                {
                    foreach (var p in products)
                    {
                        Products.Add(p);
                    }
                }
            }
            catch
            {
            }
        }
        private async Task LoadManufacturers()
        {
            var manufacturers = await _dbService.GetManufacturersAsync();
            if (manufacturers != null)
            {
                manufacturers.Insert(0, new Manufacturer { IdManufacturer = null, NameManufacturer = "Все поставщики" });
                ManufacturerList = new ObservableCollection<Manufacturer>(manufacturers);
                SelectedManufacturer = ManufacturerList[0];
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
