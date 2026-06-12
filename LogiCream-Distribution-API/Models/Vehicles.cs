namespace LogiCream_Distribution_API.Models
{
    public class Vehicles
    {
        public string vehiclePlate { get; set; }
        public string make { get; set; }
        public string model { get; set; }
        public int year { get; set; }
        public decimal capacidadPesoKg { get; set; }
        public string fuelName { get; set; }
        public int fuelTypeId { get; set; }
    }
    public class FuelType
    {
        public int fuelTypeId { get; set; }
        public string fuelName { get; set; }
    }
}
