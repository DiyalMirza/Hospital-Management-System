using cloudscribe.Pagination.Models;
using Hospital.Models;
using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("admin")]
    public class RoomsController : Controller
    {
       
        private IRoomService _room;

        public RoomsController(IRoomService room)
        {
            _room = room;
        }

        public IActionResult Index(int pageNumber=1, int pageSize=10)
        {
            var rooms = _room.GetAll(pageNumber, pageSize);

            // Log the number of rooms to check if data is returned
            System.Diagnostics.Debug.WriteLine($"Number of rooms returned: {rooms.Data.Count}");

            return View(rooms);

        }

        public IActionResult Delete(int id)
        {
            _room.DeleteRoom(id); 
            return RedirectToAction("Index");
        }







        // GET: /Room/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Clear the session flag to allow new submission
            //HttpContext.Session.Remove("FormSubmitted");
            HttpContext.Session.SetString("FormSubmitted", "0");

            var viewModel = _room.GetRoomById(id); // Get data from service
            return View(viewModel); // Return Edit.cshtml with data
        }

        // POST: /Room/Edit
        [HttpPost]
        public IActionResult Edit(RoomViewModel vm)
        {
            // Check if the form has already been submitted
            if (HttpContext.Session.GetString("FormSubmitted") == "1")
            {
                // Prevent further submissions and redirect to a message page
                return RedirectToAction("AlreadySubmitted");
            }

            _room.UpdateRoom(vm); // Update using service
            HttpContext.Session.SetString("FormSubmitted", "1"); // ✅ Set flag
            Task.Delay(200).Wait();
            return RedirectToAction("Index"); // Go back to list page
        }




        // GET: /Room/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Clear the session flag to allow new submission
            //HttpContext.Session.Remove("FormSubmitted");
            HttpContext.Session.SetString("FormSubmitted", "0");

            return View(); // Return empty form for Create
        }

        // POST: /Room/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomViewModel vm)
        {
            // Check if the form has already been submitted
            if (HttpContext.Session.GetString("FormSubmitted") == "1")
            {
                // Prevent further submissions and redirect to a message page
                return RedirectToAction("AlreadySubmitted");
            }

            _room.InsertRoom(vm); // Save new Room
            HttpContext.Session.SetString("FormSubmitted", "1"); // ✅ Set flag
            Task.Delay(200).Wait();
            return RedirectToAction("Index");
        }






        // Action to show the 'Already Submitted' message
        public IActionResult AlreadySubmitted()
        {
            // This view will display a message informing the user that the form has already been submitted
            return View();
        }
    }
}
