using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.EntityLayer.Entities
{
    public class MovieAward
    {
        public int MovieAwardId { get; set; }
        public int? AwardYear { get; set; }

        public int AwardId { get; set; }
        public Award Award { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        public int? ActorId { get; set; }
        public Actor? Actor { get; set; }

        public int? DirectorId { get; set; }
        public Director? Director { get; set; }

    }
}
