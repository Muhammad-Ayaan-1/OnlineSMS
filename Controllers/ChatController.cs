using Microsoft.AspNetCore.Mvc;
using OnlineSMS.Models;

namespace OnlineSMS.Controllers
{
        public class ChatController : Controller
        {
            private readonly OnlineSmsContext db;

            public ChatController(OnlineSmsContext context)
            {
                db = context;
            }

            public IActionResult Index(int friendId)
            {
            if (HttpContext.Session.GetInt32("id") == null)
            {
                return RedirectToAction("Login", "Home");
            }
            
                int myId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

                var friend = db.Users.FirstOrDefault(u => u.UserId == friendId);

                ViewBag.FriendId = friendId;
                ViewBag.FriendName = friend.Username;
            ViewBag.FriendImage = friend.Image;

                return View();
            }

            // Get Messages (AJAX)
            public IActionResult GetMessages(int friendId)
            {
                int myId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

                var messages = db.Messages
                    .Where(m => (m.SenderId == myId && m.ReceiverId == friendId) ||
                                (m.SenderId == friendId && m.ReceiverId == myId))
                    .OrderBy(m => m.SentAt)
                    .Select(m => new {
                        senderId = m.SenderId,
                        text = m.Text,
                        date = m.SentAt
                    }).ToList();

                return Json(messages);
            }

            // Send Message
            [HttpPost]
            public IActionResult SendMessage(int friendId, string message)
            {
                int myId = Convert.ToInt32(HttpContext.Session.GetInt32("id"));

                Message msg = new Message()
                {
                    SenderId = myId,
                    ReceiverId = friendId,
                    Text = message,
                    SentAt = DateTime.Now
                };

                db.Messages.Add(msg);
                 db.SaveChanges();

                return Ok();
            }
        }

    }

