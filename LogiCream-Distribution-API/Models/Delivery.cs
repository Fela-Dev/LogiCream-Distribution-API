namespace LogiCream_Distribution_API.Models
{
    public class Delivery
    {
        public string deliveryId { get; set; }
        public string routeId { get; set; }
        public string vehiclePlate { get; set; }
        public string employeeId { get; set; }
        public DateOnly deliveryDate { get; set; }
        public bool isCompleted { get; set; }

    }
    public class DeliveryDetails
    {
        public string deliveryDetailsId { get; set; }
        public string deliveryId { get; set; }
        public string orderId { get; set; }
        public int deliveryOrder {  get; set; }//orden de entrega
    }

    public class Route
    {
        public string routeId { get; set; }
        public string routeName { get; set; }
        public string routeDescription { get; set; }


    }  
}
