using System;

namespace ProiectInchirieriSportive.Models
{
    public class Raport
    {
        public int Id { get; set; }

        public string Titlu { get; set; }

        public string Descriere { get; set; }

        public DateTime DataGenerare { get; set; }
    }
}