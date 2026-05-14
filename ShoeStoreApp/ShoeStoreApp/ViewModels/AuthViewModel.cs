using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ShoeStoreApp.Models;
using ShoeStoreApp.Service;

namespace ShoeStoreApp.ViewModels
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        private readonly DbService _dbService;
        private string _login = "";
        private string _password = "";

        public string Login 
        { 
            get 
            { 
                return _login; 
            } 
            set 
            { 
                _login = value; 
                OnPropertyChanged(); 
            } 
        }

        public string Password 
        { 
            get 
            { 
                return _password; 
            } 
            set 
            { 
                _password = value; 
                OnPropertyChanged(); 
            } 
        }

        public static User? CurrentUser { get; set; }
        public ICommand LoginCommand { get; }
        public ICommand GuestCommand { get; }

        public AuthViewModel()
        {
            _dbService = new DbService();
            
            LoginCommand = new Command(async () => await LoginUser());
            GuestCommand = new Command(async () => 
            { 
                CurrentUser = null; 
                await Shell.Current.GoToAsync("MainPage"); 
            });
        }

        private async Task LoginUser()
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                return;
            }

            try
            {
                var user = await _dbService.LoginAsync(Login, Password);
                if (user != null)
                {
                    Login = string.Empty;
                    Password = string.Empty;
                    CurrentUser = user;
                    await Shell.Current.GoToAsync("MainPage");
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("Ошибка", "Неверные данные", "ОК");
                }
            }
            catch
            {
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
