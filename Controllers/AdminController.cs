using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineSMS.Models;
using System.Diagnostics;

namespace OnlineSMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly OnlineSmsContext db;
        public AdminController(ILogger<AdminController> logger, OnlineSmsContext db)
        {
            _logger = logger;
            this.db = db;
        }

        public IActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AdminLogin(Admin data)
        {
            var user = db.Admins.Where(a => a.AdminName == data.AdminName && a.AdminPassword == data.AdminPassword).FirstOrDefault();
            if (user == null)
            {
                TempData["notfound"] = "No Admin Found!";
                return View(user);
            }
            else
            {
                HttpContext.Session.SetString("name", user.AdminName);
                //HttpContext.Session.SetString("password", user.AdminPassword);
                TempData["AdminLogin"] = "Successfully Logged in as Admin";
                return RedirectToAction("Index");
            }
        }

        
        public async Task<IActionResult> PayView()
        {
            var pav = await db.Payments.ToListAsync();
            return View(pav);
        }
        //public async Task<IActionResult> Edit(int id)
        //{
        //    if (HttpContext.Session.GetString("name") == null)
        //    {
        //        TempData["login required"] = "Logged in Required! Please login as Admin first...";
        //        return RedirectToAction("AdminLogin");
        //    }
        //    else
        //    {
        //        var employee = await db.Users.FindAsync(id);
        //    return View(employee);

        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(int id, User obj)
        //{
        //    if (obj.UserId != id)
        //    {
        //        return Content("No Data Found!");
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        db.Update(obj);
        //        await db.SaveChangesAsync();
        //        TempData["SuccessMsg"] = "Data is successfully Updated!";
        //        return RedirectToAction("Index");

        //    }
        //    return View(obj);
        //}

        //Details

        public async Task<IActionResult> Details(int id)
        {
            if (HttpContext.Session.GetString("name") == null)
            {
                TempData["login required"] = "Logged in Required! Please login as Admin first...";
                return RedirectToAction("AdminLogin");
            }
            else
            {
                var employee = await db.Users.FindAsync(id);
            if (employee == null)
            {
                return Content("No Data Found");
            }
            return View(employee);

            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("name") == null)
            {
                TempData["login required"] = "Logged in Required! Please login as Admin first...";
                return RedirectToAction("AdminLogin");
            }
            else
            {
                var employee = await db.Users.FindAsync(id);
            if (employee != null)
            {
                db.Remove(employee);
                await db.SaveChangesAsync();
                TempData["SuccessMsg"] = "Data is successfully Deleted!";
                return RedirectToAction("Index");

            }
            else
            {
                TempData["ErrorMsg"] = "Data not found!";
                return RedirectToAction("Index");

            }

            }
            //return View(obj);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["logout"] = "Logout Successful!";
            return RedirectToAction("AdminLogin");
        }
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("name") == null)
            {
                TempData["login required"] = "Logged in Required! Please login as Admin first...";
                return RedirectToAction("AdminLogin");
            }
            else
            {
                var users = await db.Users.ToListAsync();
                var admin = HttpContext.Session.GetString("name"); 

            return View(users);
            }
        }

        //Services

        public IActionResult AddService()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddService(AddService obj)
        {
            if (ModelState.IsValid)
            {
                await db.AddAsync(obj);
                await db.SaveChangesAsync();
                TempData["Success"] = "service add....";
                return RedirectToAction("ServiceList");
            }
            return View(obj);
        }

        //------------------------------------------

        public async Task<IActionResult> ServiceList()
        {
            var serv = await db.AddServices.ToListAsync();
            return View(serv);
        }

        //---------------------------------------

        public async Task<IActionResult> EditService(int id)
        {

            var service = await db.AddServices.FindAsync(id);
            return View(service);
        }
        [HttpPost]
        public async Task<IActionResult> EditService(int id, AddService obj)
        {
            if(obj.ServiceId != id)
            {
                return Content("No data found");
            }
            if(ModelState.IsValid)
            {
                db.Update(obj);
                await db.SaveChangesAsync();
                return RedirectToAction("ServiceList");
            }
            return View(obj);
        }

        // yah delete karne ke liye hai service ko admin ke liye
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await db.AddServices.FindAsync(id);
            if (service!=null)
            {
                db.Remove(service);
                await db.SaveChangesAsync();
                return RedirectToAction("ServiceList");
            }
            else
            {
                TempData["error"] = "Data not found";
            }
            return View();
        }

   
        public async Task<IActionResult> Payments()
        {
            var pav = await db.Payments.ToListAsync();
            if (pav == null)
            {
                TempData["null"] = "No Transactions records!";
            }
            return View(pav);
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
