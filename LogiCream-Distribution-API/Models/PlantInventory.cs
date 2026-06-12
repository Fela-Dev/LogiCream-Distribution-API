namespace LogiCream_Distribution_API.Models
{
    public class PlantInventory
    {
        String creamID { get; set; }
        int stock {  get; set; }
        DateOnly lastUpdated { get; set; }
    }
}
