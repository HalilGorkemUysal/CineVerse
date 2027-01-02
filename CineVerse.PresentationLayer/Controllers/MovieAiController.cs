using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieAiController : Controller
    {
        private readonly IMovieAiService _movieAiService;
        private readonly ILogger<MovieAiController> _logger;

        public MovieAiController(IMovieAiService movieAiService, ILogger<MovieAiController> logger)
        {
            _movieAiService = movieAiService;
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(string question)
        {
            question = (question ?? "").Trim();
            if (question.Length == 0 || question.Length > 140)
                return BadRequest();

            ViewBag.Question = question;

            try
            {
                return PartialView("_MovieAiResultPartial", await _movieAiService.AskAsync(question));
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                _logger.LogError(ex, "CineVerse AI cevap veremedi");

                var message = (ex as HttpRequestException)?.StatusCode == HttpStatusCode.TooManyRequests
                    ? "Şu anda çok fazla istek var. Lütfen biraz sonra tekrar deneyin."
                    : "Şu anda cevap veremiyorum. Lütfen biraz sonra tekrar deneyin.";
                return PartialView("_MovieAiResultPartial", new MovieAiResult { Message = message });
            }
        }
    }
}