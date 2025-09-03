using Microsoft.Data.SqlClient;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;
using System.Data;
using System.Reflection.Metadata;

namespace MovieTicketBooking.Services
{
    public class MovieService : IMovieService
    {
        private readonly string _connectionString;

        public MovieService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

       
        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            var movies = new List<Movie>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetAllMovies", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                movies.Add(MapMovie(reader));
            }

            return movies;
        }

        
        public async Task<Movie?> GetMovieByIdAsync(string movieId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetMovieById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@movie_id", movieId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapMovie(reader);
            }
            return null;
        }

        
        public async Task<bool> InsertMovieAsync(Movie movie)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("InsertMovie", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@movie_id", movie.MovieId);
            cmd.Parameters.AddWithValue("@title", movie.Title);
            cmd.Parameters.AddWithValue("@duration", movie.Duration);
            cmd.Parameters.AddWithValue("@release_date", movie.ReleaseDate);
            cmd.Parameters.AddWithValue("@genre", movie.Genre);
            cmd.Parameters.AddWithValue("@ratings", movie.Ratings);

            await conn.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

       
        public async Task<bool> UpdateMovieAsync(Movie movie)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateMovie", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@movie_id", movie.MovieId);
            cmd.Parameters.AddWithValue("@title", movie.Title);
            cmd.Parameters.AddWithValue("@duration", movie.Duration);
            cmd.Parameters.AddWithValue("@release_date", movie.ReleaseDate);
            cmd.Parameters.AddWithValue("@genre", movie.Genre);
            cmd.Parameters.AddWithValue("@ratings", movie.Ratings);

            await conn.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

       
        public async Task<bool> DeleteMovieAsync(string movieId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DeleteMovieById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@movie_id", movieId);

            await conn.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        
        public async Task<List<Movie>> SearchMoviesByTitleAsync(string keyword)
        {
            var movies = new List<Movie>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SearchMoviesByTitle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@title_keyword", keyword);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                movies.Add(MapMovie(reader));
            }

            return movies;
        }

       
        private Movie MapMovie(SqlDataReader reader)
        {
            return new Movie
            {
                MovieId = reader["movie_id"].ToString()!,
                Title = reader["title"].ToString()!,
                Duration = reader["duration"] != DBNull.Value ? Convert.ToInt32(reader["duration"]) : 0,
                ReleaseDate = reader["release_date"] != DBNull.Value ? Convert.ToDateTime(reader["release_date"]) : DateTime.MinValue,
                Genre = reader["genre"].ToString()!,
                Ratings = reader["ratings"] != DBNull.Value ? Convert.ToDecimal(reader["ratings"]) : 0,
                PosterUrl = reader["poster_url"].ToString()
            };
        }
    }
}
