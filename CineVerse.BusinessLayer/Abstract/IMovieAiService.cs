using CineVerse.BusinessLayer.Models;
using System.Threading.Tasks;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IMovieAiService
    {
        Task<MovieAiResult> AskAsync(string question);
    }
}