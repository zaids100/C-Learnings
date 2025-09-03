namespace Practice
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            MovieManager<ActionMovie> ActionMovieManager = new MovieManager<ActionMovie>();
            ActionMovieManager.AddMovie(new ActionMovie("Die Hard", "John McTiernan", 1988, "Bruce Willis", 7));
            ActionMovieManager.AddMovie(new ActionMovie("Mad Max: Fury Road", "George Miller", 2015, "Tom Hardy", 6));
            ActionMovieManager.DisplayInfo();

            MovieManager<ComedyMovie> ComedyMovieManager = new MovieManager<ComedyMovie>();
            ComedyMovieManager.AddMovie(new ComedyMovie("Superbad", "Greg Mottola", 2007, "Jonah Hill", 8));
            ComedyMovieManager.AddMovie(new ComedyMovie("The Hangover", "Todd Phillips", 2009, "Bradley Cooper", 9));
            ComedyMovieManager.DisplayInfo();

            ActionMovieManager.ListMoviesByYear(1988);
            ComedyMovieManager.ListMoviesByYear(2007);
            

        }

    }

}