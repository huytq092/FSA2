using CarManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagementSystem.DAL
{
    public class CarRepository
    {
        private readonly string _connectionString;

        public CarRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<CarInfo> GetCars(string? searchText = null)
        {
            using var context = new CarManagementDbContext(_connectionString);
            var query = context.Cars
                .AsNoTracking()
                .Include(c => c.Color)
                .Include(c => c.Fuel)
                .Include(c => c.Engine)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(c => c.CarName.Contains(searchText));
            }

            return query.OrderBy(c => c.CarID).ToList();
        }

        public CarInfo? GetCarById(int carId)
        {
            using var context = new CarManagementDbContext(_connectionString);
            return context.Cars.FirstOrDefault(c => c.CarID == carId);
        }

        public void AddCar(CarInfo car)
        {
            using var context = new CarManagementDbContext(_connectionString);
            context.Cars.Add(car);
            context.SaveChanges();
        }

        public void UpdateCar(CarInfo car)
        {
            using var context = new CarManagementDbContext(_connectionString);
            context.Cars.Update(car);
            context.SaveChanges();
        }

        public void DeleteCar(int carId)
        {
            using var context = new CarManagementDbContext(_connectionString);
            var car = context.Cars.First(c => c.CarID == carId);
            context.Cars.Remove(car);
            context.SaveChanges();
        }

        public List<Color> GetColors()
        {
            using var context = new CarManagementDbContext(_connectionString);
            return context.Colors.AsNoTracking().OrderBy(c => c.ColorName).ToList();
        }

        public List<Engine> GetEngines()
        {
            using var context = new CarManagementDbContext(_connectionString);
            return context.Engines.AsNoTracking().OrderBy(e => e.Type).ToList();
        }

        public Fuel? GetFuelByName(string fuelName)
        {
            using var context = new CarManagementDbContext(_connectionString);
            return context.Fuels.FirstOrDefault(f => f.FuelName == fuelName);
        }
    }
}
