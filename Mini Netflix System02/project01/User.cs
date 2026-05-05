using System.Collections.Generic;

namespace project01
{
    public class User
    {
        public string Name { get; set; }
        public List<string> History { get; set; } = new List<string>();

        public User(string name)
        {
            Name = name;
        }

        public string WatchMovie(Movie movie)
        {
            string msg = $"{Name} watched {movie.Name} | Genre: {movie.Genre}";
            History.Add(msg);
            return msg;
        }

        public string RateMovie(Movie movie, int rate)
        {
            string msg = $"{Name} rated {movie.Name} | Genre: {movie.Genre} = {rate}/10";
            History.Add(msg);
            return msg;
        }
    }
}