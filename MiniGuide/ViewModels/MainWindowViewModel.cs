using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniGuide.Data;
using MiniGuide.Models;
using MiniGuide.Views;

namespace MiniGuide.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<Product> _displayedProducts = new();
    
    public MainWindowViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        using var dbContext = new AppDbContext();
        var productsList = dbContext.Products.ToList();
        DisplayedProducts = new ObservableCollection<Product>(productsList);
    }
    
    [RelayCommand]
    public void Login()
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Application.Current.Windows[0]?.Close();
    }
}