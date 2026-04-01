using Avalonia.Controls;
using PracTask6.ViewModels;

namespace PracTask6;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}