using ShoeStoreApp.Models;
using ShoeStoreApp.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ShoeStoreApp.ViewModels
{
    public class AddEditProductPageViewModel : BindableObject
    {
        private readonly DbService _dbService;
        private Product _currentProduct;

        private string _article;
        public string Article { get => _article; set { _article = value; OnPropertyChanged(); } }

        private string _name;
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }

        private string _category;
        public string Category { get => _category; set { _category = value; OnPropertyChanged(); } }

        private decimal _price;
        public decimal Price { get => _price; set { _price = value; OnPropertyChanged(); } }

        private int _discount;
        public int Discount { get => _discount; set { _discount = value; OnPropertyChanged(); } }

        private int _count;
        public int Count { get => _count; set { _count = value; OnPropertyChanged(); } }

        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }

        private ObservableCollection<Manufacturer> _manufacturerList = new();
        public ObservableCollection<Manufacturer> ManufacturerList { get => _manufacturerList; set { _manufacturerList = value; OnPropertyChanged(); } }

        private Manufacturer _selectedManufacturer;
        public Manufacturer SelectedManufacturer { get => _selectedManufacturer; set { _selectedManufacturer = value; OnPropertyChanged(); } }

        private ObservableCollection<NameProduct> _nameProductList = new();
        public ObservableCollection<NameProduct> NameProductList { get => _nameProductList; set { _nameProductList = value; OnPropertyChanged(); } }

        private NameProduct _selectedNameProduct;
        public NameProduct SelectedNameProduct { get => _selectedNameProduct; set { _selectedNameProduct = value; OnPropertyChanged(); } }

        private ObservableCollection<Category> _categoryList = new();
        public ObservableCollection<Category> CategoryList { get => _categoryList; set { _categoryList = value; OnPropertyChanged(); } }

        private Category _selectedCategory;
        public Category SelectedCategory { get => _selectedCategory; set { _selectedCategory = value; OnPropertyChanged(); } }

        private ObservableCollection<Supplier> _supplierList = new();
        public ObservableCollection<Supplier> SupplierList { get => _supplierList; set { _supplierList = value; OnPropertyChanged(); } }

        private Supplier _selectedSupplier;
        public Supplier SelectedSupplier { get => _selectedSupplier; set { _selectedSupplier = value; OnPropertyChanged(); } }

        private FileResult? _selectedImageFile;

        public string? ImagePreview
        {
            get
            {
                if (_selectedImageFile != null)
                    return _selectedImageFile.FullPath;

                if (_currentProduct != null && !string.IsNullOrEmpty(_currentProduct.Photo))
                    return $"http://localhost:5081/images/{_currentProduct.Photo}"; 

                return null;
            }
        }
        private async Task SelectPhotoAsync()
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите изображение",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                _selectedImageFile = result;

                OnPropertyChanged(nameof(ImagePreview));
            }
        }
        public bool IsEditMode => _currentProduct != null;

        public ICommand DeleteProductCommand { get; }

        public Command ChangePhotoCommand { get; }
        public Command SaveCommand { get; }

        public AddEditProductPageViewModel(Product product = null)
        {
            _dbService = new DbService();
            _currentProduct = product;

            ChangePhotoCommand = new Command(async () => await SelectPhotoAsync());
            SaveCommand = new Command(async () => await SaveProductAsync());
            DeleteProductCommand = new Command(async () => await DeleteProductAsync());

            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await LoadDictionariesAsync();

        if (_currentProduct != null)
            {
                Article = _currentProduct.Article;
                Price = _currentProduct.Price;
                Discount = _currentProduct.Discount;
                Count = _currentProduct.Count;
                Description = _currentProduct.Description;
                OnPropertyChanged(nameof(ImagePreview));
                SelectedNameProduct = NameProductList.FirstOrDefault(x => x.IdNameProduct == _currentProduct.IdNameProductFk);
                SelectedCategory = CategoryList.FirstOrDefault(x => x.IdCategory == _currentProduct.IdCategoryFk);
                SelectedManufacturer = ManufacturerList.FirstOrDefault(x => x.IdManufacturer == _currentProduct.IdManufacturerFk);
                SelectedSupplier = SupplierList.FirstOrDefault(x => x.IdSupplier == _currentProduct.IdSuppliersFk);
            }
        }

        private async Task LoadDictionariesAsync()
        {
            var names = await _dbService.GetNamesAsync();
            var cats = await _dbService.GetCategoriesAsync();
            var mans = await _dbService.GetManufacturersAsync();
            var sups = await _dbService.GetSuppliersAsync();

            foreach (var item in names) NameProductList.Add(item);
            foreach (var item in cats) CategoryList.Add(item);
            foreach (var item in mans) ManufacturerList.Add(item);
            foreach (var item in sups) SupplierList.Add(item);
        }

        private async Task DeleteProductAsync()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Подтверждение", "Вы уверены, что хотите удалить этот товар?", "Да", "Нет");

            if (confirm)
            {
                bool success = await _dbService.DeleteProductAsync(Article);

                if (success)
                {
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Ошибка", "Не удалось удалить товар", "OK");
                }
            }
        }
        private async Task SaveProductAsync()
        {
            if (Price <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Цена должна быть больше нуля!", "OK");
                return;
            }
            if (Count < 0)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Количество не может быть отрицательным!", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(Article))
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Заполните артикул и название!", "OK");
                return;
            }
            if (Article.Length > 6)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Артикул не может быть длиннее 6 символов!", "OK");
                return;
            }
            if (Discount < 0)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Скидка не может быть отрицательной!", "OK");
                return;
            }
            if (SelectedNameProduct == null || SelectedCategory == null ||
        SelectedManufacturer == null || SelectedSupplier == null || Description == null)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Заполните все поля", "OK");
                return;
            }
            var p = new Product
            {
                Article = this.Article,
                Price = this.Price,
                Discount = this.Discount,
                Count = this.Count,
                Description = this.Description,
                IdNameProductFk = this.SelectedNameProduct?.IdNameProduct ?? 0,
                IdCategoryFk = this.SelectedCategory?.IdCategory ?? 0,
                IdManufacturerFk = this.SelectedManufacturer?.IdManufacturer ?? 0,
                IdSuppliersFk = this.SelectedSupplier?.IdSupplier ?? 0
            };

            bool success = await _dbService.SaveProductAsync(p, _selectedImageFile);

            if (success)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", "Сервер отклонил сохранение. Проверьте логи.", "OK");
            }
        }

        
    }
}
