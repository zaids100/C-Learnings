using MovieTicketBooking.Models;

namespace MovieTicketBooking.Repository
{
    public interface IBookingService
    {
        Task<List<Booking>> GetAllBookingsAsync();
        Task<List<Booking>> GetBookingsByUserAsync(string userId);
        Task<bool> InsertBookingAsync(Booking booking);
        Task<bool> UpdateBookingStatusAsync(string bookingId, string newStatus);
        Task<decimal> GetTotalRevenueByMovieAsync(string movieId);
    }
}
