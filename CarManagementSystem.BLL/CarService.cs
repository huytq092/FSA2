using CarManagementSystem.DAL;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.BLL
{
    public class CarService
    {
        private readonly CarRepository _repository;

        public CarService(string connectionString)
        {
            _repository = new CarRepository(connectionString);
        }

        public List<CarInfo> GetCars(string? searchText = null) => _repository.GetCars(searchText);
        public CarInfo? GetCarById(int carId) => _repository.GetCarById(carId);
        public List<Color> GetColors() => _repository.GetColors();
        public List<Engine> GetEngines() => _repository.GetEngines();
        public Fuel? GetFuelByName(string fuelName) => _repository.GetFuelByName(fuelName);

        public void AddCar(CarInfo car)
        {
            _repository.AddCar(car);
        }

        public void UpdateCar(CarInfo car)
        {
            _repository.UpdateCar(car);
        }

        public void DeleteCar(int carId)
        {
            _repository.DeleteCar(carId);
        }
    }
}
