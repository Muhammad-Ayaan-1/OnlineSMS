using Azure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using OnlineSMS.Models;
using System;
using System.IO;
using System.Linq;

public class HomeController : Controller
{
    private readonly OnlineSmsContext db;
    private readonly IWebHostEnvironment env;

    public HomeController(OnlineSmsContext db, IWebHostEnvironment env)
    {
        this.db = db;
        this.env = env;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(User obj)
    {
        var userinfo = db.Users.Where(x => x.Email == obj.Email && x.Password== obj.Password).FirstOrDefault();
        if (userinfo == null)
        {
            TempData["fail"] = "Login failed! Email is not valid...";

            return View(userinfo);

        }
        else
        {
            HttpContext.Session.SetString("name", userinfo.Username);
            HttpContext.Session.SetInt32("id", userinfo.UserId);
            HttpContext.Session.SetString("img", userinfo.Image?? "");


            TempData["success"] = "Successfully Login!";
            return RedirectToAction("Index");
        }

    }
    
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["logout"] = "Logout Successful!";
        return RedirectToAction("login");
    }
    //Edit Profile
    public async Task<IActionResult> EditProfile(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user); // Ye user object view me bhej rahe hain
    }

    // 🔹 POST: Save Edited Profile
    [HttpPost]
    public async Task<IActionResult> EditProfile(User data)
    {
        var user = await db.Users.FindAsync(data.UserId);
        if (user == null)
        {
            return NotFound();
        }

        // 🔹 Image Update
        if (data.ImageFile != null)
        {
            // Purani image delete
            if (!string.IsNullOrEmpty(user.Image))
            {
                var oldImagePath = Path.Combine(env.WebRootPath, "images", user.Image);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            // New image save
            string filename = Guid.NewGuid().ToString() + "_" + data.ImageFile.FileName;
            string filepath = Path.Combine(env.WebRootPath, "images", filename);
            await data.ImageFile.CopyToAsync(new FileStream(filepath, FileMode.Create));
            user.Image = filename;
        }

        // 🔹 Other fields update
        user.Username = data.Username;
        user.Email = data.Email;
        user.Mobile = data.Mobile;
        user.Address = data.Address;
        user.Gender = data.Gender;
        user.Dob = data.Dob;
        user.MaritalStatus = data.MaritalStatus;
        user.Hobbies = data.Hobbies;
        user.Likes = data.Likes;
        user.Dislikes = data.Dislikes;
        user.Cuisines = data.Cuisines;
        user.Sports = data.Sports;
        user.Qualification = data.Qualification;
        user.School = data.School;
        user.College = data.College;
        user.WorkStatus = data.WorkStatus;
        user.Organization = data.Organization;
        user.Designation = data.Designation;

        db.Users.Update(user);
        await db.SaveChangesAsync();

        TempData["success"] = "Profile updated successfully!";
        //return RedirectToAction("EditProfile", new { id = user.UserId });
        return RedirectToAction("Index");
    }

    public IActionResult Signup()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Signup(User data)
    {
        User obj = new User();

        if (data.ImageFile != null)
        {
            string filename = Guid.NewGuid().ToString() + "_" + data.ImageFile.FileName;
            string filepath = Path.Combine(env.WebRootPath, "images", filename);
            await data.ImageFile.CopyToAsync(new FileStream(filepath, FileMode.Create));
            obj.Image = filename;
        }

        obj.Username = data.Username;
        obj.Email = data.Email;
        obj.Password = data.Password;
        obj.Mobile = data.Mobile;
        obj.Address = data.Address;
        obj.Gender = data.Gender;
        obj.Dob = data.Dob;
        obj.MaritalStatus = data.MaritalStatus;
        obj.Hobbies = data.Hobbies;
        obj.Likes = data.Likes;
        obj.Dislikes = data.Dislikes;
        obj.Cuisines = data.Cuisines;
        obj.Sports = data.Sports;
        obj.Qualification = data.Qualification;
        obj.School = data.School;
        obj.College = data.College;
        obj.WorkStatus = data.WorkStatus;
        obj.Organization = data.Organization;
        obj.Designation = data.Designation;

        await db.Users.AddAsync(obj);
        await db.SaveChangesAsync();

        TempData["success"] = "Add user successfully";
        return RedirectToAction("Login");
    }




}