using System.Windows;
using MiniGuide.ViewModels;

namespace MiniGuide.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = new LoginViewModel();
    }
}