using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;

namespace MovieTicketBooking.Pages
{
    public class AllBookingsModel : PageModel
    {
        private readonly IBookingService _bookingService;
        public List<Booking> Bookings { get; set; } = new();

        public AllBookingsModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task OnGetAsync()
        {
            Bookings = await _bookingService.GetAllBookingsAsync();
        }
    }
}
