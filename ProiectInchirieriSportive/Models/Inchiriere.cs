using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectInchirieriSportive.Models
{
    public class Inchiriere
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; } 

        public int EchipamentId { get; set; }

        public Echipament Echipament { get; set; } 

        public DateTime DataInchiriere { get; set; }

        public DateTime DataReturnareEstimata { get; set; }

        public DateTime? DataReturnareReala { get; set; }

        public decimal CostTotal { get; set; }
        public int Cantitate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
