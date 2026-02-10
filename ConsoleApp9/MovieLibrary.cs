using System;

namespace ConsoleApp9
{
    public class Movie
    {
        public string Title;
        public string Genre;
        public int DurationMinutes;
        public double Rating;

        public Movie(string t, string g, int d, double r)
        {
            Title = t; Genre = g; DurationMinutes = d; Rating = r;
        }
    }

    public class MovieLibrary
    {
        private static List<Movie> allMovies = new List<Movie>();

        public void AddMovie(Movie m) => allMovies.Add(m);

        public static int TotalMoviesCount => allMovies.Count;

        public List<Movie> GetMoviesByGenre(string genre)
        {
            return allMovies.FindAll(m => m.Genre == genre);
        }

        public static List<Movie> GetGlobalTopRated(int count)
        {
            return allMovies.OrderByDescending(m => m.Rating).Take(count).ToList();
        }
    }

}
