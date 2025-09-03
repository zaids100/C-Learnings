public interface IMovie<T>
{
    void AddMovie(T movie);
    void DeleteMovie(string movieName);
    List<T> GetMovies();
    void ListMoviesByYear(int year);
    void ListMoviesByDirector(string director);
    void ListMoviesByRating(int rating);
    void DisplayInfo();
}