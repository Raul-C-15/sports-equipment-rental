using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectInchirieriSportive.Models
{
    public class Plata
    {
        public int Id { get; set; }

        public int InchiriereId { get; set; }

        public Inchiriere Inchiriere { get; set; }

        public decimal Suma { get; set; }

        public DateTime DataPlata { get; set; }

        public string MetodaPlata { get; set; } = string.Empty;
    }
}
