using System;

namespace ProiectInchirieriSportive.Models
{
    public class Notificare
    {
        public int Id { get; set; }

        public string Titlu { get; set; }

        public string Mesaj { get; set; }

        public DateTime DataNotificare { get; set; }

        public bool Citita { get; set; }

        public int? ClientId { get; set; }

        public string DestinatarRol { get; set; }
    }
}