using MovieTicketBooking.Models;
namespace MovieTicketBooking.Repository
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(string movieId);
        Task<bool> InsertMovieAsync(Movie movie);
        Task<bool> UpdateMovieAsync(Movie movie);
        Task<bool> DeleteMovieAsync(string movieId);
        Task<List<Movie>> SearchMoviesByTitleAsync(string keyword);
    }
}
