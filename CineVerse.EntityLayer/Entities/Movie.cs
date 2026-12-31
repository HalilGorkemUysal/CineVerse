namespace CineVerse.EntityLayer.Entities
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public string MovieOriginalTitle { get; set; }
        public string MovieSlug { get; set; }
        public string MovieDescription { get; set; }
        public string? MovieShortDescription { get; set; }
        public string MovieTagline { get; set; }
        public string MoviePosterUrl { get; set; }
        public string MovieCoverImageUrl { get; set; }
        public string MovieTrailerUrl { get; set; }
        public string MovieVideoUrl { get; set; }
        public DateTime MovieReleaseDate { get; set; }
        public int MovieDuration { get; set; }
        public decimal MovieImdbRating { get; set; }
        public string MovieAgeRating { get; set; }
        public string MovieQuality { get; set; }
        public string MovieLanguage { get; set; }
        public string MovieCountry { get; set; }
        public decimal MovieBudget { get; set; }
        public decimal MovieBoxOffice { get; set; }
        public int MovieViewCount { get; set; }
        public bool MovieIsFeatured { get; set; }
        public bool MovieIsTrending { get; set; }
        public int? MovieTrendingOrder { get; set; }
        public bool MovieIsWeeklyTop10 { get; set; }
        public int? MovieWeeklyTop10Order { get; set; }
        public bool MovieIsEditorsPick { get; set; }
        public bool MovieIsMindBending { get; set; }
        public bool MovieStatus { get; set; }
        public DateTime MovieCreatedDate { get; set; } = DateTime.Now;

        public List<MovieActor> MovieActors { get; set; } = new();

        public int? GenreId { get; set; }
        public Genre Genre { get; set; }

        public List<MovieAward> MovieAwards { get; set; } = new();

        public List<MovieDirector> MovieDirectors { get; set; } = new();

    }
}