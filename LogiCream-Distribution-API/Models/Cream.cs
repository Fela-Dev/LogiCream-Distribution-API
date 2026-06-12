namespace LogiCream_Distribution_API.Models
{
    public class Cream
    {
        public string CreamID { get; set; }
        public string CreamName { get; set; }
        public string CreamDescription { get; set; }
        public string CreamType { get; set; }
        public string CreamTypeID { get; set; }
        public string Flavor { get; set; }
        public decimal Price { get; set; }
        public decimal WeightGrams { get; set; }
    }
    /*
     * 
     * SELECT TOP (1000) [CreamID]
      ,[CreamTypeID]
      ,[CreamName]
      ,[Flavor]
      ,[Price]
      ,[WeightGrams]
  FROM [CreamKing].[dbo].[Cream]

     */
}
