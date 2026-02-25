using Microsoft.AspNetCore.Mvc;
using MovieBooker.Mvc.Services;
using MovieBooker.Mvc.Models.DTOs;
namespace MovieBooker.Mvc.Controllers
{
    public class BookingsController : Controller
    {
        private readonly BookingApiClient BookingApiClient;
        private readonly SeatApiClient SeatApiClient;
        public BookingsController(BookingApiClient bookingApiClient, SeatApiClient seatApiClient)
        {
            BookingApiClient = bookingApiClient;
            SeatApiClient= seatApiClient;
        }

        // GET: /Bookings/Create?showTimeId=3
        public async Task<IActionResult> Create(int showTimeId)
        {
            // Call backend API to get seats for this showtime
            var seats = await SeatApiClient.GetAvailableSeatsAsync(showTimeId);

            ViewBag.Seats = seats;

            return View(new CreateBookingDto
            {
                ShowTimeId = showTimeId
            });
        }


        // POST: /Bookings/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var booking = await BookingApiClient.BookAsync(dto);

            return RedirectToAction("Details", new { id = booking.Id });
        }

        // GET: /Bookings/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var booking = await BookingApiClient.GetAsync(id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // GET: /Bookings/Cancel/5
        public async Task<IActionResult> Cancel(int id)
        {
            await BookingApiClient.CancelAsync(id);
            return RedirectToAction("Details", new { id });
        }
    }
}
