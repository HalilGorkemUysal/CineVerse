using CineVerse.EntityLayer.Entities;
using System.Collections.Generic;

namespace CineVerse.BusinessLayer.Models
{
    public class MovieAiResult
    {
        public string Message { get; set; } = "";
        public List<MovieAiItem> Items { get; set; } = new();
    }
}

