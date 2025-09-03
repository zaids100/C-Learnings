class MovieManager<T> : IMovie<T> where T : IMovieBase
{
    private List<T> Movies = new List<T>();

    public void AddMovie(T Movie)
    {
        Movies.Add(Movie);
        return;
    }

    public void DeleteMovie(string MovieName)
    {
        Movies.Remove(Movies.FirstOrDefault(m => m.Title == MovieName));
    }

    public List<T> GetMovies()
    {
        return Movies;
    }

    public void ListMoviesByYear(int Year)
    {
        List<T> movies = Movies.Where(m => m.ReleaseYear == Year).ToList();
        foreach (var movie in movies)
        {
            Console.WriteLine($"{movie.Title} ({movie.ReleaseYear})");
        }
    }

    public void ListMoviesByDirector(string Director)
    {
        List<T> movies = Movies.Where(m => m.Director == Director).ToList();
        foreach (var movie in movies)
        {
            Console.WriteLine($"{movie.Title} by {movie.Director}");
        }
    }

    public void ListMoviesByRating(int Rating)
    {
        List<T> movies = Movies.Where(m => m.Rating >= Rating).ToList();
        foreach (var movie in movies)
        {
            Console.WriteLine($"{movie.Title} - Rating: {movie.Rating}");
        }
    }

    public void DisplayInfo()
    {
        foreach (var movie in Movies)
        {
            Console.WriteLine($"Title: {movie.Title}, Director: {movie.Director}, Year: {movie.ReleaseYear}, Main Actor: {movie.MainActor}, Rating: {movie.Rating}");
        }
    }

}