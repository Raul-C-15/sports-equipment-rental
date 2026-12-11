using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectInchirieriSportive.Models
{
    public class Echipament
    {
        public int Id { get; set; }

        public string Denumire { get; set; } = string.Empty;

        public string Categorie { get; set; } = string.Empty;

        public decimal PretPeZi { get; set; }

        public int StocTotal { get; set; }

        public int StocDisponibil { get; set; }

        public string Stare { get; set; } = string.Empty;

        public List<Inchiriere> Inchirieri { get; set; } = new List<Inchiriere>();

        public override string ToString()
        {
            return $"{Denumire} - {Categorie} - {PretPeZi} lei/zi - Disponibil: {StocDisponibil}";
        }
    }
}
