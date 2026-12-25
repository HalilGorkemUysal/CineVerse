using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DtoLayer.MovieDtos
{
    public class ResultMovieDto
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public string MovieDescription { get; set; }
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
        public string GenreTitle { get; set; }
    }
}
