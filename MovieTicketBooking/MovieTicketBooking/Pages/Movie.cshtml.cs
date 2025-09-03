using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;
using MovieTicketBooking.Models;

namespace MovieTicketBooking.Pages
{
    public class MoviesModel : PageModel
    {
        private readonly IMovieService _movieService;
        public List<Movie> Movies { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public MoviesModel(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!string.IsNullOrEmpty(Search))
            {
                Movies = await _movieService.SearchMoviesByTitleAsync(Search);
            }
            else
            {
                Movies = await _movieService.GetAllMoviesAsync();
            }

            return Page();
        }
    }
}
