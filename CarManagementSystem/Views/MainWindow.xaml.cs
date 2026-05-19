using System.Windows;
using CarManagementSystem.ViewModels;

namespace CarManagementSystem.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var vm = new MainWindowViewModel(AppConfig.ConnectionString);
            vm.RequestClose += Close;
            DataContext = vm;
        }
    }
}
