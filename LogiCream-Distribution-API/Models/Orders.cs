namespace LogiCream_Distribution_API.Models
{

    public class Orders
    {
        public string orderID { get; set; }
        public string customerID { get; set; }
        public DateOnly orderDate { get; set; }
        public decimal totalAmount { get; set; }
        public decimal descount { get; set; }
        public decimal finalAmount { get; set; }
        public bool orderStatus { get; set; }
    }
    public class OrderDetails
    {
        public string orderDetailsID { get; set; }
        public string orderID { get; set; }
        public string creamID { get; set; }
        public int quantity { get; set; }
        public decimal unitPrice { get; set; }
        public decimal totalLinePrice { get; set; }
    }
}
