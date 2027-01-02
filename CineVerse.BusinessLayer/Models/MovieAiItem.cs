using CineVerse.EntityLayer.Entities;

namespace CineVerse.BusinessLayer.Models
{
    public class MovieAiItem
    {
        public Movie Movie { get; set; }
        public string Reason { get; set; } = "";
    }
}