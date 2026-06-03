using System.Windows;
using MiniGuide.ViewModels;

namespace MiniGuide.Views;

public partial class ClientWindow : Window
{
    public ClientWindow()
    {
        InitializeComponent();
        DataContext = new ClientViewModel();
    }
}