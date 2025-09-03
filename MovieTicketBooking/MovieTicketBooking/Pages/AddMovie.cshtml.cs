using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Models;

namespace MovieTicketBooking.Pages
{
    public class AddMovieModel : PageModel
    {
        private readonly IMovieService _movieService;

        [BindProperty]
        public Movie Movie { get; set; } = new();

        public string? Message { get; set; }

        public AddMovieModel(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            bool success = await _movieService.InsertMovieAsync(Movie);
            if (success)
                return RedirectToPage("/Movie");

            Message = "Failed to add movie.";
            return Page();
        }
    }
}
