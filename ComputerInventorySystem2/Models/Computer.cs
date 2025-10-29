namespace ComputerInventorySystem2.Models
{
    public class Computer
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; }
        public string Model { get; set; }
        public string Processor { get; set; }
        public string RAM { get; set; }
        public string Storage { get; set; }
        public string Status { get; set; } = "В эксплуатации";
        public string Department { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
    }
}