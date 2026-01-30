using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineSMS.Models;
using OnlineSMS.Models.ViewModels;

namespace OnlineSMS.Controllers
{
    public class ServiceController : Controller
    {
        private readonly ILogger<ServiceController> _logger;
        private readonly OnlineSmsContext db;

        public ServiceController(ILogger<ServiceController> logger, OnlineSmsContext db)
        {
            _logger = logger;
            this.db = db;
        }
        public IActionResult Index()
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

            var services = db.AddServices
                .Select(s => new ServiceViewModel
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    Price = s.ServicePrice,
                    IsActivated = db.Payments
                        .Any(p => p.UserId == userId && p.ServiceId == s.ServiceId)
                }).ToList();

            return View(services);
        }
        public IActionResult Payment()
        {
            return View();
        }

       

        [HttpPost]
        public async Task<IActionResult> Payment(Payment obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            // Logged-in user id session se lena
            var userId = HttpContext.Session.GetInt32("id");

            if (userId == null)
            {
                TempData["Fail"] = "Please login first";
                return RedirectToAction("Login");
            }

            obj.UserId = userId.Value;
            obj.PaymentDate = DateTime.Now;

            await db.Payments.AddAsync(obj);
            await db.SaveChangesAsync();

            TempData["pay"] = "Payment Activated Successfully ✅";
            return RedirectToAction("Index");

        }
    }
}
