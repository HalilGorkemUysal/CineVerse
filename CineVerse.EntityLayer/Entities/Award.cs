using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.EntityLayer.Entities
{
    public class Award
    {
        public int AwardId { get; set; }
        public string AwardName { get; set; }
        public List<MovieAward> MovieAwards { get; set; } = new();
    }
}
