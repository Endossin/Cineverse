namespace MovieHubApi.Models
{
    public class Serie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        public string PosterPath { get; set; } = string.Empty;
        public string BackdropPath { get; set; } = string.Empty;
        public double VoteAverage { get; set; }
        public string FirstAirDate { get; set; } = string.Empty;
        public List<string> Genres { get; set; } = new();
        public int NumberOfSeasons { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<string> Cast { get; set; } = new();
        public string Type { get; set; } = "serie";
    }
}