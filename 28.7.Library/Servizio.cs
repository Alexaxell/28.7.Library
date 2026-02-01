using System;

namespace _28._7.Library
{
    public class Servizio
    {
        private string _descrizione;

        public DateTime Data { get; set; }
        public int Quantita { get; set; }
        public int Prezzo { get; set; }

        public string Descrizione
        {
            get
            {
                return _descrizione;
            }
            set
            {
                if (value.ToLower().Trim() == "colazione in camera" ||
                    value.ToLower().Trim() == "bevande e cibo nel mini bar" ||
                    value.ToLower().Trim() == "internet" ||
                    value.ToLower().Trim() == "letto aggiuntivo" ||
                    value.ToLower().Trim() == "culla")
                    _descrizione = value;
                else
                    throw new ArgumentException("La descrizione deve essere necessariamente colazione in camera, bevande e cibo nel mini bar, internet, letto aggiuntivo, culla");
            }
        }
    }
}