namespace CinemaAPI.DTOs.Movies
{
    public class MovieCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}