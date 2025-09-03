using System;

namespace MovieTicketBooking.Models
{
    public class Booking
    {
        public string BookingId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string MovieId { get; set; } = string.Empty;
        public DateTime BookingTime { get; set; }
        public DateTime ShowTime { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;

        // Optionally add navigation properties (if needed for joins later)
        public Movie? Movie { get; set; }
        public Customer? Cust { get; set; }
    }
}
