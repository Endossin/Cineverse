namespace MovieHubApi.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public string PosterPath { get; set; } = string.Empty;
        public string BackdropPath { get; set; } = string.Empty;
        public double VoteAverage { get; set; }
        public string ReleaseDate { get; set; } = string.Empty;
        public List<string> Genres { get; set; } = new();
        public string Director { get; set; } = string.Empty;
        public List<string> Cast { get; set; } = new();
        public int Runtime { get; set; }
        public string Type { get; set; } = "movie";
    }
}