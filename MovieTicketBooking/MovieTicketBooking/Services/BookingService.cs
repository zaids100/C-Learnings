using Microsoft.Data.SqlClient;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;
using System.Data;

namespace MovieTicketBooking.Services
{
    public class BookingService : IBookingService
    {
        private readonly string _connectionString;

        public BookingService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        
        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            var bookings = new List<Booking>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetAllBookings", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                bookings.Add(MapBooking(reader));
            }
            return bookings;
        }

       
        public async Task<List<Booking>> GetBookingsByUserAsync(string userId)
        {
            var bookings = new List<Booking>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetBookingsByUser", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@user_id", userId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                bookings.Add(MapBooking(reader));
            }
            return bookings;
        }

        
        public async Task<bool> InsertBookingAsync(Booking booking)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("InsertBooking", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@booking_id", booking.BookingId);
            cmd.Parameters.AddWithValue("@user_id", booking.UserId);
            cmd.Parameters.AddWithValue("@movie_id", booking.MovieId);
            cmd.Parameters.AddWithValue("@show_time", booking.ShowTime);
            cmd.Parameters.AddWithValue("@price", booking.Price);
            cmd.Parameters.AddWithValue("@status", booking.Status);

            await conn.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

       
        public async Task<bool> UpdateBookingStatusAsync(string bookingId, string newStatus)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UpdateBookingStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@booking_id", bookingId);
            cmd.Parameters.AddWithValue("@new_status", newStatus);

            await conn.OpenAsync();
            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }


        private Booking MapBooking(SqlDataReader reader)
        {
            return new Booking
            {
                BookingId = reader["booking_id"].ToString()!,
                UserId = reader["user_id"].ToString()!,
                MovieId = reader["movie_id"].ToString()!,
                BookingTime = reader["booking_time"] != DBNull.Value
                                ? Convert.ToDateTime(reader["booking_time"])
                                : DateTime.MinValue,
                ShowTime = reader["show_time"] != DBNull.Value
                                ? Convert.ToDateTime(reader["show_time"])
                                : DateTime.MinValue,
                Price = reader["price"] != DBNull.Value
                                ? Convert.ToDecimal(reader["price"])
                                : 0,
                Status = reader["status"].ToString()!
            };
        }
        public async Task<decimal> GetTotalRevenueByMovieAsync(string movieId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetTotalRevenueByMovie", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@movie_id", movieId);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
    }
}
