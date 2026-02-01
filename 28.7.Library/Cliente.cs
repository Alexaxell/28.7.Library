namespace _28._7.Library
{
    public class Cliente
    {
        public int CodiceFiscale { get; set; }
        public string Cognome { get; set; }
        public string Nome { get; set; }
        public string Citta { get; set; }
        public string Provincia { get; set; }
        public string EMail { get; set; }
        public int Telefono { get; set; }
        public int Cellulare { get; set; }
        public Prenotazione Prenotazione { get; set; }
    }
}