using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class MovieValidator : AbstractValidator<Movie>
    {
        public MovieValidator()
        {
            // Temel bilgiler
            RuleFor(x => x.MovieTitle)
                .NotEmpty().WithMessage("Film başlığı boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Film başlığı en fazla 150 karakter olabilir.");

            RuleFor(x => x.MovieOriginalTitle)
                .MaximumLength(150).WithMessage("Orijinal başlık en fazla 150 karakter olabilir.");

            RuleFor(x => x.GenreId)
                .GreaterThan(0).WithMessage("Lütfen bir kategori seçin.");

            RuleFor(x => x.MovieTagline)
                .MaximumLength(200).WithMessage("Slogan en fazla 200 karakter olabilir.");

            RuleFor(x => x.MovieDescription)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");

            // Yayın bilgileri
            RuleFor(x => x.MovieReleaseDate)
                .NotEmpty().WithMessage("Çıkış tarihi seçilmelidir.");

            RuleFor(x => x.MovieDuration)
                .InclusiveBetween(1, 600).WithMessage("Süre 1 ile 600 dakika arasında olmalıdır.");

            RuleFor(x => x.MovieImdbRating)
                .InclusiveBetween(0, 10).WithMessage("IMDb puanı 0 ile 10 arasında olmalıdır.");

            RuleFor(x => x.MovieLanguage)
                .MaximumLength(50).WithMessage("Dil en fazla 50 karakter olabilir.");

            RuleFor(x => x.MovieCountry)
                .MaximumLength(60).WithMessage("Ülke en fazla 60 karakter olabilir.");

            RuleFor(x => x.MovieBudget)
                .GreaterThanOrEqualTo(0).WithMessage("Bütçe negatif olamaz.");

            RuleFor(x => x.MovieBoxOffice)
                .GreaterThanOrEqualTo(0).WithMessage("Gişe hasılatı negatif olamaz.");

            // Medya
            RuleFor(x => x.MoviePosterUrl)
                .NotEmpty().WithMessage("Afiş URL boş bırakılamaz.")
                .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("Geçerli bir afiş URL'si girin.");

            RuleFor(x => x.MovieCoverImageUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("Geçerli bir kapak görseli URL'si girin.");

            RuleFor(x => x.MovieTrailerUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("Geçerli bir fragman URL'si girin.");

            RuleFor(x => x.MovieVideoUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("Geçerli bir video URL'si girin.");

            // Trend
            RuleFor(x => x.MovieTrendingOrder)
                .InclusiveBetween(1, 10)
                .WithMessage("Trend sırası 1 ile 10 arasında olmalıdır.");

            RuleFor(x => x.MovieTrendingOrder)
                .Null()
                .When(x => !x.MovieIsTrending)
                .WithMessage("Trend sırası girmek için Trend seçeneği açık olmalıdır.");

            RuleFor(x => x.MovieTrendingOrder)
                .NotNull()
                .When(x => x.MovieIsTrending)
                .WithMessage("Film trend olarak işaretliyse trend sırası girilmelidir.");

            RuleFor(x => x.MovieWeeklyTop10Order)
                .InclusiveBetween(1, 10)
                .WithMessage("Haftalık sıra 1 ile 10 arasında olmalıdır.");

            RuleFor(x => x.MovieWeeklyTop10Order)
                .Null()
                .When(x => !x.MovieIsWeeklyTop10)
                .WithMessage("Haftalık sıra girmek için Haftanın Top 10'u seçeneği açık olmalıdır.");

            RuleFor(x => x.MovieWeeklyTop10Order)
                .NotNull()
                .When(x => x.MovieIsWeeklyTop10)
                .WithMessage("Film Haftanın Top 10'unda ise haftalık sıra girilmelidir.");

            RuleFor(x => x.MovieShortDescription)
                .MaximumLength(200).WithMessage("Kısa açıklama en fazla 200 karakter olabilir.");



            RuleForEach(x => x.MovieActors).ChildRules(actor =>
            {
                actor.RuleFor(y => y.ActorId)
                    .GreaterThan(0).WithMessage("Lütfen bir oyuncu seçin.");
                actor.RuleFor(y => y.CharacterName)
                    .NotEmpty().WithMessage("Karakter adı boş bırakılamaz.")
                    .MaximumLength(100).WithMessage("Karakter adı en fazla 100 karakter olabilir.");
            });

            RuleForEach(x => x.MovieDirectors).ChildRules(director =>
            {
                director.RuleFor(y => y.DirectorId)
                    .GreaterThan(0).WithMessage("Lütfen bir yönetmen seçin.");
            });

            RuleForEach(x => x.MovieAwards).ChildRules(award =>
            {
                award.RuleFor(y => y.AwardId)
                    .GreaterThan(0).WithMessage("Lütfen bir ödül seçin.");
            });
        }
    }
}