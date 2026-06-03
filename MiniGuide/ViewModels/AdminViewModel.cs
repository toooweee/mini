using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniGuide.Data;
using MiniGuide.Models;
using MiniGuide.Views;

namespace MiniGuide.ViewModels;

public partial class AdminViewModel : ObservableObject
{
    [ObservableProperty] 
    private User _currentUser = null!;
    [ObservableProperty]
    private ObservableCollection<Product> _displayedProducts = new();
    [ObservableProperty]
    private Product? _selectedProduct;
    
    public AdminViewModel(User user)
    {
        CurrentUser = user;
        LoadData();
    }

    private void LoadData()
    {
        using var dbContext = new AppDbContext();
        var productsList = dbContext.Products.ToList();
        DisplayedProducts = new ObservableCollection<Product>(productsList);
    }
    
    [RelayCommand]
    private void Logout()
    {
        var mainWindow = new MainWindow();
        mainWindow.Show();
        Application.Current.Windows[0]?.Close();
    }
    
}