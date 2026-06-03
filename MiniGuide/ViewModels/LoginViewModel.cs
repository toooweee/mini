using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniGuide.Data;
using MiniGuide.Models;
using MiniGuide.Views;

namespace MiniGuide.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty] private string _login = null!;
    [ObservableProperty] private string _password = null!;
    [ObservableProperty] private string _errorMessage = null!;

    [RelayCommand]
    private void SignIn()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните все поля!";
            return;
        }

        using var dbContext = new AppDbContext();
        
        var user = dbContext.Users.FirstOrDefault(u => u.Login == Login);
        if (user == null || user.Password != Password)
        {
            ErrorMessage = "Невалидные данные";
            return;
        }

        switch (user.Role.Name)
        {
            case "ADMIN":
                var adminWindow = new AdminWindow(user);
                adminWindow.Show();
                Application.Current.Windows[0]?.Close();
                break;
            case "CLIENT":
                var clientWindow = new ClientWindow();
                clientWindow.Show();
                Application.Current.Windows[0]?.Close();
                break;
            default:
                ErrorMessage = "Невалидная роль. Обратитесь к администратору!";
                return;
        }
    }
}