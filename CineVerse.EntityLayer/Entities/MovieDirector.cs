using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.EntityLayer.Entities
{
    public class MovieDirector
    {
        public int MovieDirectorId { get; set; }
        public string? DirectorNotes { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        
        public int DirectorId { get; set; }
        public Director Director { get; set; }
    }
}
