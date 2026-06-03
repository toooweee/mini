using System.Windows;
using MiniGuide.Models;
using MiniGuide.ViewModels;

namespace MiniGuide.Views;

public partial class AdminWindow : Window
{
    public AdminWindow(User user)
    {
        InitializeComponent();
        DataContext = new AdminViewModel(user);
    }
}