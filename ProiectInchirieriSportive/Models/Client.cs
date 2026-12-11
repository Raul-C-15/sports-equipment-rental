using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectInchirieriSportive.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string Nume { get; set; } = string.Empty;

        public string Prenume { get; set; } = string.Empty;

        public string Telefon { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<Inchiriere> Inchirieri { get; set; } = new List<Inchiriere>();

        public override string ToString()
        {
            return $"{Nume} {Prenume} - {Telefon}";
        }
    }
}
