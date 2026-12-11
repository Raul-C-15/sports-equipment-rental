using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectInchirieriSportive.Models
{
    public class Utilizator
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Parola { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;
    }
}
