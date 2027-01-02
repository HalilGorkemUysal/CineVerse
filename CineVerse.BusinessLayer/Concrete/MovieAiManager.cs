using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Models;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieAiManager : IMovieAiService
    {
        private const string Model = "gemini-3.5-flash-lite";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;
        private readonly IMovieDal _movieDal;

        public MovieAiManager(HttpClient httpClient, IMovieDal movieDal)
        {
            _httpClient = httpClient;
            _movieDal = movieDal;
        }

        public async Task<MovieAiResult> AskAsync(string question)
        {
            // 1. Filmleri veritabanından al
            var movies = _movieDal.GetMoviesForAi();

            // 2. Kuralları, film listesini ve soruyu Gemini'ye gönder
            var request = new
            {
                systemInstruction = new { parts = new[] { new { text = BuildInstruction(movies) } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = question } } } },
                generationConfig = new { responseMimeType = "application/json", temperature = 0.3 }
            };

            var response = await _httpClient.PostAsJsonAsync($"v1beta/models/{Model}:generateContent", request);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini hatası: {body}", null, response.StatusCode);

            // 3. Cevabı oku
            var answer = ReadAnswer(body);

            // 4. Yalnızca veritabanında gerçekten olan filmleri göster
            var result = new MovieAiResult { Message = answer.Message ?? "" };
            foreach (var item in (answer.Movies ?? new()).DistinctBy(x => x.Id).Take(8))
            {
                var movie = movies.FirstOrDefault(x => x.MovieId == item.Id);
                if (movie != null)
                    result.Items.Add(new MovieAiItem { Movie = movie, Reason = item.Reason ?? "" });
            }

            return result;
        }

        private static string BuildInstruction(List<Movie> movies)
        {
            return """
                Sen CineVerse film sitesinin asistanısın.
                Kurallar:
                - Yalnızca aşağıdaki film listesine dayanarak cevap ver. Listede olmayan filmi önerme, listede olmayan bilgiyi uydurma.
                - Kullanıcının yazdığı dilde, en fazla 2-3 cümleyle cevap ver.
                - Soruya uyan en fazla 8 filmi, en uygundan başlayarak seç. Uyan film yoksa bunu söyle ve movies listesini boş bırak.
                - Tür, yıl, süre, oyuncu veya yönetmen istendiyse yalnızca bu şarta uyan filmleri seç.
                - Soru filmlerle ilgili değilse yalnızca filmler hakkında yardımcı olabildiğini söyle ve movies listesini boş bırak.
                - reason: filmin neden uyduğunu anlatan en fazla 6 kelime.
                Yalnızca şu biçimde JSON döndür:
                {"message":"cevap","movies":[{"id":1,"reason":"kısa neden"}]}

                FİLM LİSTESİ:

                """ + string.Join("\n", movies.Select(ToLine));
        }

        // Her film tek satır
        private static string ToLine(Movie movie)
        {
            var directors = string.Join(", ", movie.MovieDirectors.Select(x => $"{x.Director.FirstName} {x.Director.LastName}"));
            var actors = string.Join(", ", movie.MovieActors.OrderBy(x => x.CastOrder).Take(8).Select(x => $"{x.Actor.ActorName} {x.Actor.ActorSurname}"));
            var awards = string.Join(", ", movie.MovieAwards.Select(x => x.Award.AwardName).Distinct());

            return $"id:{movie.MovieId} | {movie.MovieOriginalTitle} ({movie.MovieTitle}) | tür: {movie.Genre?.GenreTitle}"
                + $" | yıl: {movie.MovieReleaseDate.Year} | süre: {movie.MovieDuration} dk"
                + $" | imdb: {movie.MovieImdbRating.ToString("0.0", CultureInfo.InvariantCulture)} | yaş: {movie.MovieAgeRating}"
                + $" | dil: {movie.MovieLanguage} | ülke: {movie.MovieCountry} | yönetmen: {directors} | oyuncular: {actors}"
                + $" | ödüller: {awards} | konu: {movie.MovieShortDescription ?? movie.MovieDescription}";
        }

        private static GeminiAnswer ReadAnswer(string body)
        {
            using var document = JsonDocument.Parse(body);

            // Güvenlik filtresine takılan sorularda cevap gelmez
            if (!document.RootElement.TryGetProperty("candidates", out var candidates)
                || candidates.GetArrayLength() == 0
                || !candidates[0].TryGetProperty("content", out var content)
                || !content.TryGetProperty("parts", out var parts))
                throw new JsonException($"Gemini cevap üretmedi: {body}");

            var text = string.Concat(parts.EnumerateArray()
                .Where(x => x.TryGetProperty("text", out _))
                .Select(x => x.GetProperty("text").GetString()));

            return JsonSerializer.Deserialize<GeminiAnswer>(text, JsonOptions)
                ?? throw new JsonException("Gemini boş cevap döndürdü.");
        }

        private class GeminiAnswer
        {
            public string? Message { get; set; }
            public List<GeminiMovie>? Movies { get; set; }
        }

        private class GeminiMovie
        {
            public int Id { get; set; }
            public string? Reason { get; set; }
        }
    }
}