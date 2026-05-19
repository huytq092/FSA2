namespace CarManagementSystem.ViewModels
{
    public class CarListItemViewModel
    {
        public int CarID { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int YearOfManufacture { get; set; }
        public decimal Price { get; set; }
        public string FuelName { get; set; } = string.Empty;
        public string EngineType { get; set; } = string.Empty;
        public string Features { get; set; } = string.Empty;
    }
}
