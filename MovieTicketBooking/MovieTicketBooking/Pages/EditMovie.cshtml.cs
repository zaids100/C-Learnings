using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Models;

namespace MovieTicketBooking.Pages
{
    public class EditMovieModel : PageModel
    {
        private readonly IMovieService _movieService;

        [BindProperty]
        public Movie Movie { get; set; } = new();

        public EditMovieModel(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
                return RedirectToPage("/Movie");

            Movie = movie;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            bool success = await _movieService.UpdateMovieAsync(Movie);
            if (success)
                return RedirectToPage("/Movie");

            ModelState.AddModelError("", "Failed to update movie.");
            return Page();
        }
    }
}
