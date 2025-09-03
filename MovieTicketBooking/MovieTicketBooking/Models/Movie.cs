namespace MovieTicketBooking.Models
{
    public class Movie
    {
        public string MovieId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public decimal Ratings { get; set; }
        public string? PosterUrl { get; set; }
    }
}