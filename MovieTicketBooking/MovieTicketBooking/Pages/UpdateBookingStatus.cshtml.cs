using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;

namespace MovieTicketBooking.Pages
{
    public class UpdateBookingStatusModel : PageModel
    {
        private readonly IBookingService _bookingService;

        [BindProperty]
        public string BookingId { get; set; } = string.Empty;

        [BindProperty]
        public string NewStatus { get; set; } = string.Empty;

        public UpdateBookingStatusModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void OnGet()
        {
            
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(BookingId) || string.IsNullOrEmpty(NewStatus))
            {
                ModelState.AddModelError("", "Booking ID and Status are required.");
                return Page();
            }

            var success = await _bookingService.UpdateBookingStatusAsync(BookingId, NewStatus);
            if (success)
                return RedirectToPage("/AllBookings"); // or wherever you want

            ModelState.AddModelError("", "Failed to update booking status.");
            return Page();
        }
    }
}
