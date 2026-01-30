using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineSMS.Models;
using System.Linq;

namespace OnlineSMS.Controllers
{
    public class FriendController : Controller
    {
        private readonly OnlineSmsContext db;

        public FriendController(OnlineSmsContext db)
        {
            this.db = db;
        }
        //        public async Task<IActionResult> AddFriend()
        //{
        //    int loginUserId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

        //    var users = await db.Users
        //        .Where(u => u.UserId != loginUserId) // 🔥 login user exclude
        //        .ToListAsync();

        //    return View(users);
        //}
        public IActionResult Reject(int requestId)
        {
            var request = db.FriendRequests.FirstOrDefault(x => x.Id == requestId);

            if (request != null)
            {
                db.FriendRequests.Remove(request);
                db.SaveChanges();
            }

            return RedirectToAction("Requests");
        }


        public async Task<IActionResult> AddFriend()
        {
            var sessionId = HttpContext.Session.GetInt32("id");

            if (sessionId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            int loginUserId = sessionId.Value;

            var users = await db.Users
                .Where(u => u.UserId != loginUserId)
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.Email,
                    u.Gender,
                    u.Image,

                    // 🔥 REQUEST STATUS LOGIC
                    RequestStatus =
                        db.FriendRequests.Any(fr =>
                            fr.SenderId == loginUserId &&
                            fr.ReceiverId == u.UserId &&
                            fr.Status == false
                        ) ? "Pending" :

                        db.Friends.Any(f =>
                            (f.UserId == loginUserId && f.FriendUserId == u.UserId) ||
                            (f.UserId == u.UserId && f.FriendUserId == loginUserId)
                        ) ? "Accepted" :

                        "None"
                })
                .ToListAsync();

            return View(users);
        }


        // 🔹 SEND FRIEND REQUEST
        public IActionResult SendRequest(int receiverId)
        {
            int senderId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

            bool alreadySent = db.FriendRequests.Any(x =>
                x.SenderId == senderId && x.ReceiverId == receiverId && x.Status == false);

            if (!alreadySent)
            {
                FriendRequest fr = new FriendRequest()
                {
                    SenderId = senderId,
                    ReceiverId = receiverId
                };

                db.FriendRequests.Add(fr);
                db.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }
       

        // 🔹 VIEW FRIEND REQUESTS
        public IActionResult Requests()
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

            var requests = db.FriendRequests
                .Where(x => x.ReceiverId == userId && x.Status == false)
                .Select(x => new
                {
                    x.Id,
                    SenderName = x.Sender.Username,
                    SenderId = x.SenderId
                }).ToList();

            return View(requests);
        }

        public IActionResult MyFriends()
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

            var friends = db.Friends
                .Include(f => f.User)
                .Include(f => f.FriendUser)
                .Where(f => f.UserId == userId || f.FriendUserId == userId)
                .Select(f => new
                {
                    FriendId = (f.UserId == userId) ? f.FriendUser!.UserId : f.User!.UserId,
                    FriendName = (f.UserId == userId) ? f.FriendUser!.Username : f.User!.Username,
                    FriendImage = (f.UserId == userId) ? f.FriendUser!.Image : f.User!.Image
                })
                .ToList();

            return View(friends);
        }


        // 🔹 ACCEPT REQUEST
        public IActionResult Accept(int requestId)
        {
            var request = db.FriendRequests.FirstOrDefault(x => x.Id == requestId);

            if (request != null)
            {
                // Add both users as friends
                db.Friends.Add(new Friend
                {
                    UserId = request.SenderId,
                    FriendUserId = request.ReceiverId
                });


                // Remove request
                db.FriendRequests.Remove(request);
                db.SaveChanges();
            }

            return RedirectToAction("Requests");
        }
    }
}
