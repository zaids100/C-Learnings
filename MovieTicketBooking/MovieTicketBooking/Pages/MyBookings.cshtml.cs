using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Pages
{
    public class MyBookingsModel : PageModel
    {
        private readonly IBookingService _bookingService;
        public List<Booking> Bookings { get; set; } = new();

        public MyBookingsModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task OnGetAsync(string userId)
        {
            Bookings = await _bookingService.GetBookingsByUserAsync(userId);
        }
    }
}
