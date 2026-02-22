namespace DonutSystemsApi_test.Models
{
    public class DonatInfo
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public int Amount { get; set; }
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; } 
    }
}