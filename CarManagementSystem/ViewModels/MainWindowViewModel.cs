using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CarManagementSystem.BLL;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly CarService _carService;
        private readonly string _connectionString;

        public ObservableCollection<CarListItemViewModel> Cars { get; } = new();

        private CarListItemViewModel? _selectedCar;
        public CarListItemViewModel? SelectedCar
        {
            get => _selectedCar;
            set
            {
                _selectedCar = value;
                OnPropertyChanged();
                UpdateCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public RelayCommand SearchCommand { get; }
        public RelayCommand AddCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand CloseCommand { get; }

        public event Action? RequestClose;

        public MainWindowViewModel(string connectionString)
        {
            _connectionString = connectionString;
            _carService = new CarService(connectionString);

            SearchCommand = new RelayCommand(LoadCars);
            AddCommand = new RelayCommand(AddCar);
            UpdateCommand = new RelayCommand(UpdateCar, () => SelectedCar != null);
            DeleteCommand = new RelayCommand(DeleteCar, () => SelectedCar != null);
            CloseCommand = new RelayCommand(() => RequestClose?.Invoke());

            LoadCars();
        }

        public void LoadCars()
        {
            Cars.Clear();
            foreach (var c in _carService.GetCars(SearchText))
            {
                Cars.Add(new CarListItemViewModel
                {
                    CarID = c.CarID,
                    CarName = c.CarName,
                    Brand = c.Brand,
                    Model = c.Model,
                    YearOfManufacture = c.YearOfManufacture,
                    Price = c.Price,
                    FuelName = c.Fuel?.FuelName ?? string.Empty,
                    EngineType = c.Engine?.Type ?? string.Empty,
                    Features = c.Features
                });
            }
        }

        private void AddCar()
        {
            var vm = new CarDetailsViewModel(_connectionString);
            var window = new Views.CarDetails { DataContext = vm };
            vm.RequestClose += ok => { window.DialogResult = ok; window.Close(); };
            if (window.ShowDialog() == true)
            {
                LoadCars();
            }
        }

        private void UpdateCar()
        {
            if (SelectedCar == null) return;
            var car = _carService.GetCarById(SelectedCar.CarID);
            if (car == null)
            {
                MessageBox.Show("Car not found.");
                return;
            }

            var vm = new CarDetailsViewModel(_connectionString, car);
            var window = new Views.CarDetails { DataContext = vm };
            vm.RequestClose += ok => { window.DialogResult = ok; window.Close(); };
            if (window.ShowDialog() == true)
            {
                LoadCars();
            }
        }

        private void DeleteCar()
        {
            if (SelectedCar == null) return;
            var result = MessageBox.Show("Are you sure you want to delete this car?", "Confirm delete",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            _carService.DeleteCar(SelectedCar.CarID);
            LoadCars();
        }
    }
}
