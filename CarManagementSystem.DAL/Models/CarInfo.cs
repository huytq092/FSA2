namespace CarManagementSystem.DAL.Models
{
    public class CarInfo
    {
        public int CarID { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int YearOfManufacture { get; set; }
        public decimal Price { get; set; }
        public string Features { get; set; } = string.Empty;
        public int ColorID { get; set; }
        public int FuelID { get; set; }
        public int EngineID { get; set; }
        public DateTime OrderDate { get; set; }

        public Color? Color { get; set; }
        public Fuel? Fuel { get; set; }
        public Engine? Engine { get; set; }
    }
}
