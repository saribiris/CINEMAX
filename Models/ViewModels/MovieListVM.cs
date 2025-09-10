namespace CINEMAX.Models.ViewModels
{
    public class MovieListVM
    {
        public IEnumerable<MovieCard> Movies { get; set; } = Enumerable.Empty<MovieCard>();
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public string? Search { get; set; }
        public string? Genre { get; set; }

        public class MovieCard
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Genre { get; set; } = string.Empty;
            public string Director { get; set; } = string.Empty;
            public string Synopsis { get; set; } = string.Empty;
            public string? PosterUrl { get; set; }
            public double Average { get; set; }
            public int Votes { get; set; }
        }
    }
}
