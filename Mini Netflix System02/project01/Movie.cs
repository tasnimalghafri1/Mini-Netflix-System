namespace project01
{
    public class Movie
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public int Rate { get; set; }

        public Movie(string name, string genre, int rate)
        {
            Name = name;
            Genre = genre;
            Rate = rate;
        }

        public override string ToString()
        {
            return Name; // يظهر في ComboBox
        }
    }
}