
using System.ComponentModel.DataAnnotations;

namespace ToolLend.Mvc.Models
{
    public class RentalRequest
    {
        [Required(ErrorMessage = "Please select equipment.")]
        public int EquipmentId { get; set; }

        [Required(ErrorMessage = "Employee name is required.")]
        [StringLength(100, ErrorMessage = "Employee name cannot exceed 100 characters.")]
        public string EmployeeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rental days are required.")]
        [Range(1, 7, ErrorMessage = "Rental days must be between 1 and 7.")]
        public int RentalDays { get; set; }
    }
}
