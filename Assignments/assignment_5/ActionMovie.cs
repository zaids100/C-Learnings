class ActionMovie : IMovieBase
{
    public string Title { get; set; }
    public string Director { get; set; }
    public int ReleaseYear { get; set; }
    public string MainActor { get; set; }
    public int Rating { get; set; }

    public ActionMovie(string Title, string Director, int ReleaseYear, string MainActor, int Rating)
    {
        this.Title = Title;
        this.Director = Director;
        this.ReleaseYear = ReleaseYear;
        this.MainActor = MainActor;
        this.Rating = Rating;
    }
}
