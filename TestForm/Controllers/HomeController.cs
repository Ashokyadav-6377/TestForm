using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TestForm.Data;
using TestForm.Models;

namespace TestForm.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Roles ="Admin")]
        public IActionResult Privacy()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Form()
        {
            
            return View();
        }


public IActionResult GetEmployees()
    {
        var employees = _context.Employee
            .Include(e => e.EmployeeAddresses)
            .Select(e => new
            {
                e.Id,
                e.FirstName,
                e.LastName,
                e.Email,
                e.ProfilePicture,
                e.Gender,
                e.IsActive,
                e.PhoneNo,
                Addresses = e.EmployeeAddresses.Select(a => new
                {
                    a.AddressLine1
                })
            }).ToList();

        return Json(employees);
    }
    public IActionResult GetEmployeeById(int id)
        {
            var employee = _context.Employee.FirstOrDefault(x=> x.Id == id);
            if(employee == null)
            {
                return NotFound();
            }
            return Json(employee);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employee employee, IFormFile file)
        {
            if (employee.FirstName == null )
            {
                return BadRequest();
            }
            if (employee.Id == 0)
            {
                if (file != null && file.Length > 0)
                {
                    // ✅ Step 1: Folder path ONLY
                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                    // ✅ Step 2: Ensure folder exists
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // ✅ Step 3: Unique file name
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                    // ✅ Step 4: Full file path
                    string filePath = Path.Combine(folder, fileName);

                    // ✅ Step 5: Save file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // ✅ Step 6: Save path in DB
                    employee.ProfilePicture = "/images/" + fileName;
                }
                    _context.Employee.Add(employee);
            }
            else
            {
                var existing = _context.Employee.Find(employee.Id);
                if (existing != null)
                {
                 existing.FirstName = employee.FirstName;
                    existing.LastName = employee.LastName;
                    existing.PhoneNo = employee.PhoneNo;
                    existing.Email = employee.Email;
                    existing.Gender = employee.Gender;
                    existing.IsActive = employee.IsActive;

                    if (file != null)
                    {
                        string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                        Directory.CreateDirectory(folder);

                        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string path = Path.Combine(folder, fileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        existing.ProfilePicture = "/images/" + fileName;
                    }
                }
            }

                await _context.SaveChangesAsync();
            return RedirectToAction("Form");
        }
        [HttpDelete]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employee.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            _context.Employee.Remove(employee);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
