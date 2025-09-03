using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Pages
{
    public class CreateBookingModel : PageModel
    {
        private readonly IBookingService _bookingService;

        [BindProperty]
        public Booking NewBooking { get; set; } = new();

        public CreateBookingModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Auto-generate Booking ID
            NewBooking.BookingId = "B" + Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();
            NewBooking.Status = "Pending"; // default status

            var success = await _bookingService.InsertBookingAsync(NewBooking);
            if (success)
                return RedirectToPage("MyBookings", new { userId = NewBooking.UserId });

            ModelState.AddModelError("", "Failed to create booking.");
            return Page();
        }
    }
}
