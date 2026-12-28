
using Microsoft.AspNetCore.Mvc;

namespace YourProject.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            TempData["Message"] = "Booking confirmed successfully!";

            ViewData["HotelName"] = "Taj Hotel";

            ViewBag.RoomType = "Deluxe Room";

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            ViewBag.Message = TempData.Peek("Message");

            TempData.Keep("Message");

            return View();
        }
    }
}
