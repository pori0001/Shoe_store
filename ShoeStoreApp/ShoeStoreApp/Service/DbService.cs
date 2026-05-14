using ShoeStoreApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ShoeStoreApp.Service
{
    public class DbService
    {
        private readonly HttpClient _httpClient;

        private readonly string _baseUrl;

        public DbService()
        {
            _baseUrl = "http://localhost:5081/api/Db";
            _httpClient = new HttpClient();
        }

        public async Task<User?> LoginAsync(string login, string password)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/login", new { Login = login, Password = password });

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<User>();
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Product>?> GetProductsAsync(string? searchStr = null, int? manufacturerId = null, bool isSortDecsending = false)
        {
            try
            {
                var url = $"{_baseUrl}/products?searchTerm={searchStr}";
                if (manufacturerId != null)
                {
                    url += $"&manufacturerId={manufacturerId}";
                }
                if (isSortDecsending)
                {
                    url += "&sorted=true";
                }
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<Product>>();
                }

                return new List<Product>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting products: {ex.Message}");
                return new List<Product>();
            }
        }
        public async Task<List<Manufacturer>> GetManufacturersAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/manufacturer");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Manufacturer>>() ?? new List<Manufacturer>();
            }
            return new List<Manufacturer>();
        }
        public async Task<List<NameProduct>> GetNamesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/nameproducts");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<NameProduct>>() ?? new List<NameProduct>();
            }
            return new List<NameProduct>();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/categories");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Category>>() ?? new List<Category>();
            }
            return new List<Category>();
        }

        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/suppliers");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Supplier>>() ?? new List<Supplier>();
            }
            return new List<Supplier>();
        }
        public async Task<bool> SaveProductAsync(Product p, FileResult? selectedImage)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                var jsonProduct = JsonSerializer.Serialize(p);
                content.Add(new StringContent(jsonProduct, Encoding.UTF8, "application/json"), "productData");

                if (selectedImage != null)
                {
                    var stream = await selectedImage.OpenReadAsync();
                    content.Add(new StreamContent(stream), "imageFile", selectedImage.FileName);
                }

                var response = await _httpClient.PostAsync($"{_baseUrl}/createproduct", content);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    var errorReason = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Ошибка сервера: {errorReason}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> DeleteProductAsync(string article)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/products/{article}");

            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Application.Current.MainPage.DisplayAlert("Внимание", errorContent, "OK");
                });

                return false;
            }
        }
        public async Task<List<Order>> GetOrdersAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Order>>($"{_baseUrl}/orders") ?? new();
            }
            catch { return new List<Order>(); }
        }

        public async Task<List<PickUpPoint>> GetPickUpPointsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<PickUpPoint>>($"{_baseUrl}/pickuppoints") ?? new();
            }
            catch { return new List<PickUpPoint>(); }
        }

        public async Task<bool> SaveOrderAsync(Order order)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/orders/save", order);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/orders/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}