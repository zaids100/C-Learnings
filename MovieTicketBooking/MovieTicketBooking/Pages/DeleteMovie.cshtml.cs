using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Models;

namespace MovieTicketBooking.Pages
{
    public class DeleteMovieModel : PageModel
    {
        private readonly IMovieService _movieService;

        [BindProperty]
        public Movie Movie { get; set; } = new();

        public DeleteMovieModel(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
                return RedirectToPage("/Movies");

            Movie = movie;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            bool success = await _movieService.DeleteMovieAsync(id);
            if (success)
                return RedirectToPage("/Movie");

            ModelState.AddModelError("", "Failed to delete movie.");
            return Page();
        }
    }
}
