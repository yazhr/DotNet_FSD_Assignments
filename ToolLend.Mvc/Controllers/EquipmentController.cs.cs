
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ToolLend.Mvc.Models;

namespace ToolLend.Mvc.Controllers
{
    public class EquipmentController : Controller
    {
        // In-memory equipment sample data
        private static readonly List<Equipment> equipmentList = new()
        {
            new Equipment
            {
                EquipmentId = 201,
                EquipmentName = "Digital Multimeter",
                Category = "Testing",
                Brand = "Fluke",
                DailyRentalCost = 150
            },

            new Equipment
            {
                EquipmentId = 202,
                EquipmentName = "Cordless Drill",
                Category = "Power Tools",
                Brand = "Bosch",
                DailyRentalCost = 250
            },

            new Equipment
            {
                EquipmentId = 203,
                EquipmentName = "Laser Distance Meter",
                Category = "Measuring",
                Brand = "Leica",
                DailyRentalCost = 200
            },

            new Equipment
            {
                EquipmentId = 204,
                EquipmentName = "Thermal Imaging Camera",
                Category = "Testing",
                Brand = "FLIR",
                DailyRentalCost = 750
            },

            new Equipment
            {
                EquipmentId = 205,
                EquipmentName = "Portable Projector",
                Category = "Presentation",
                Brand = "Epson",
                DailyRentalCost = 500
            }
        };

        // Display equipment and search by name
        public IActionResult Index(string searchString)
        {
            ViewBag.ApplicationName = "ToolLend - Equipment Rental Portal";

            ViewData["Department"] = "Engineering Department";

            var equipment = equipmentList.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                equipment = equipment.Where(e =>
                    e.EquipmentName.Contains(
                        searchString,
                        StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.SearchString = searchString;

            return View(equipment.ToList());
        }

        // Display selected equipment details
        public IActionResult Details(int id)
        {
            var equipment = equipmentList.FirstOrDefault(
                e => e.EquipmentId == id);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // GET: Display rental form
        [HttpGet]
        public IActionResult Rent(int? id)
        {
            var model = new RentalRequest();

            if (id.HasValue)
            {
                model.EquipmentId = id.Value;
            }

            LoadEquipmentList();

            return View(model);
        }

        // POST: Submit rental request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Rent(RentalRequest request)
        {
            var equipment = equipmentList.FirstOrDefault(
                e => e.EquipmentId == request.EquipmentId);

            if (equipment == null)
            {
                ModelState.AddModelError(
                    "EquipmentId",
                    "Please select valid equipment.");
            }

            // Check all validation rules
            if (!ModelState.IsValid)
            {
                LoadEquipmentList();

                return View(request);
            }

            // Calculate total rental cost
            decimal totalCost =
                equipment!.DailyRentalCost * request.RentalDays;

            // Store confirmation information
            TempData["EquipmentName"] = equipment.EquipmentName;

            TempData["EmployeeName"] = request.EmployeeName;

            TempData["RentalDays"] = request.RentalDays;

            TempData["TotalCost"] = totalCost.ToString("F2");

            return RedirectToAction("Confirmation");
        }

        // Display rental confirmation
        public IActionResult Confirmation()
        {
            if (TempData["EquipmentName"] == null)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // Populate equipment dropdown
        private void LoadEquipmentList()
        {
            ViewBag.EquipmentList = new SelectList(
                equipmentList,
                "EquipmentId",
                "EquipmentName");
        }
    }
}
