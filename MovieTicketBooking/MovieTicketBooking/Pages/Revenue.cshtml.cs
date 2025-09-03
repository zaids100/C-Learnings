using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Services;

namespace MovieTicketBooking.Pages
{
    public class RevenueModel : PageModel
    {
        private readonly IBookingService _bookingService;

        [BindProperty]
        public string MovieId { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }

        public RevenueModel(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(MovieId))
            {
                ModelState.AddModelError("", "Movie ID is required.");
                return Page();
            }

            TotalRevenue = await _bookingService.GetTotalRevenueByMovieAsync(MovieId);
            return Page();
        }
    }
}
