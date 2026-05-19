using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CarManagementSystem.BLL;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.ViewModels
{
    public class CarDetailsViewModel : ViewModelBase
    {
        private readonly CarService _carService;
        private readonly bool _isEdit;

        public event Action<bool>? RequestClose;

        public ObservableCollection<int> Years { get; } = new();
        public ObservableCollection<Color> Colors { get; } = new();
        public ObservableCollection<Engine> Engines { get; } = new();

        public bool IsCarIdEnabled => !_isEdit;

        private int _carId;
        public int CarID { get => _carId; set { _carId = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private string _carName = string.Empty;
        public string CarName { get => _carName; set { _carName = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private string _brand = string.Empty;
        public string Brand { get => _brand; set { _brand = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private string _model = string.Empty;
        public string Model { get => _model; set { _model = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private int? _yearOfManufacture;
        public int? YearOfManufacture { get => _yearOfManufacture; set { _yearOfManufacture = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private decimal? _price;
        public decimal? Price { get => _price; set { _price = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private int? _colorId;
        public int? ColorID { get => _colorId; set { _colorId = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private int? _engineId;
        public int? EngineID { get => _engineId; set { _engineId = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private DateTime? _orderDate = DateTime.Today;
        public DateTime? OrderDate { get => _orderDate; set { _orderDate = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private string _fuelName = string.Empty;
        public string FuelName { get => _fuelName; set { _fuelName = value; OnPropertyChanged(); SaveCommand.RaiseCanExecuteChanged(); } }

        private bool _featureAbs;
        public bool FeatureAbs { get => _featureAbs; set { _featureAbs = value; OnPropertyChanged(); } }

        private bool _featureSunroof;
        public bool FeatureSunroof { get => _featureSunroof; set { _featureSunroof = value; OnPropertyChanged(); } }

        private bool _featureRearCamera;
        public bool FeatureRearCamera { get => _featureRearCamera; set { _featureRearCamera = value; OnPropertyChanged(); } }

        public RelayCommand SaveCommand { get; }

        public CarDetailsViewModel(string connectionString)
        {
            _carService = new CarService(connectionString);
            SaveCommand = new RelayCommand(Save, CanSave);
            LoadLookups();
            LoadYears();
        }

        public CarDetailsViewModel(string connectionString, CarInfo car) : this(connectionString)
        {
            _isEdit = true;
            CarID = car.CarID;
            CarName = car.CarName;
            Brand = car.Brand;
            Model = car.Model;
            YearOfManufacture = car.YearOfManufacture;
            Price = car.Price;
            ColorID = car.ColorID;
            EngineID = car.EngineID;
            OrderDate = car.OrderDate;
            FuelName = car.Fuel?.FuelName ?? string.Empty;

            var parts = (car.Features ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim()).ToArray();
            FeatureAbs = parts.Contains("ABS");
            FeatureSunroof = parts.Contains("Sunroof");
            FeatureRearCamera = parts.Contains("Rearview camera");
            OnPropertyChanged(nameof(IsCarIdEnabled));
        }

        private void LoadLookups()
        {
            Colors.Clear();
            foreach (var c in _carService.GetColors()) Colors.Add(c);
            Engines.Clear();
            foreach (var e in _carService.GetEngines()) Engines.Add(e);
        }

        private void LoadYears()
        {
            Years.Clear();
            for (var y = 2018; y <= DateTime.Now.Year; y++) Years.Add(y);
        }

        private bool CanSave()
        {
            return CarID > 0
                   && !string.IsNullOrWhiteSpace(CarName)
                   && !string.IsNullOrWhiteSpace(Brand)
                   && !string.IsNullOrWhiteSpace(Model)
                   && YearOfManufacture != null
                   && Price != null && Price >= 0
                   && ColorID != null
                   && EngineID != null
                   && OrderDate != null && OrderDate <= DateTime.Today
                   && (FuelName == "Petrol" || FuelName == "Diesel" || FuelName == "Electric");
        }

        private void Save()
        {
            if (!CanSave())
            {
                MessageBox.Show("Please fill valid data.");
                return;
            }

            var fuel = _carService.GetFuelByName(FuelName);
            if (fuel == null)
            {
                MessageBox.Show("Fuel type not found.");
                return;
            }

            var features = string.Join(", ", new[]
            {
                FeatureAbs ? "ABS" : null,
                FeatureSunroof ? "Sunroof" : null,
                FeatureRearCamera ? "Rearview camera" : null
            }.Where(x => x != null));

            if (_isEdit)
            {
                var existing = _carService.GetCarById(CarID);
                if (existing == null)
                {
                    MessageBox.Show("Car not found.");
                    return;
                }

                existing.CarName = CarName.Trim();
                existing.Brand = Brand.Trim();
                existing.Model = Model.Trim();
                existing.YearOfManufacture = YearOfManufacture!.Value;
                existing.Price = Price!.Value;
                existing.ColorID = ColorID!.Value;
                existing.EngineID = EngineID!.Value;
                existing.FuelID = fuel.FuelID;
                existing.OrderDate = OrderDate!.Value;
                existing.Features = features;
                _carService.UpdateCar(existing);
            }
            else
            {
                if (_carService.GetCarById(CarID) != null)
                {
                    MessageBox.Show("Car ID already exists.");
                    return;
                }

                var car = new CarInfo
                {
                    CarID = CarID,
                    CarName = CarName.Trim(),
                    Brand = Brand.Trim(),
                    Model = Model.Trim(),
                    YearOfManufacture = YearOfManufacture!.Value,
                    Price = Price!.Value,
                    ColorID = ColorID!.Value,
                    EngineID = EngineID!.Value,
                    FuelID = fuel.FuelID,
                    OrderDate = OrderDate!.Value,
                    Features = features
                };
                _carService.AddCar(car);
            }

            RequestClose?.Invoke(true);
        }
    }
}
