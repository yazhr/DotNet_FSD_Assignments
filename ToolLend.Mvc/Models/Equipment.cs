
namespace ToolLend.Mvc.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }

        public string EquipmentName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public decimal DailyRentalCost { get; set; }
    }
}
