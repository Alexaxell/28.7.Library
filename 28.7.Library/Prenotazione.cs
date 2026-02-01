using System;

namespace _28._7.Library
{
    public class Prenotazione
    {
        public DateTime DataPrenotazione { get; set; }
        public int Numero { get; set; }
        public DateTime Anno { get; set; }
        public DateTime PeriodoDiSoggiorno { get; set; }
        public int Caparra { get; set; }
        public Tariffa Tariffa { get; set; }

        public override string ToString()
        {
            return $"Data Prenotazione: {DataPrenotazione} | " +
                   $"Numero: {Numero} | " +
                   $"Anno: {Anno} | " +
                   $"PeriodoDiSoggiorno: {PeriodoDiSoggiorno} | " +
                   $"Caparra: {Caparra} | " +
                   $"Tariffa: {Tariffa}";
        }
    }
}