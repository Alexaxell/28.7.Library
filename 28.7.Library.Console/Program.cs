using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _28._7.Library.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            var gestorePrenotazioni = new GestorePrenotazioni();

            var tariffa1 = new Tariffa()
            {
                TipoCamera = "Singola",
                Trattamento = "Mezza pensione",
                PeriodoDellaAnno = new DateTime(29 / 7 / 2021),
                Prezzo = 250
            };

            var prenotazione1 = new Prenotazione()
            {
                DataPrenotazione = new DateTime(12 / 3 / 2025),
                Numero = 1,
                Anno = new DateTime(2023),
                PeriodoDiSoggiorno = new DateTime(12 / 4 / 2025),
                Caparra = 200,
                Tariffa = tariffa1
            };

            var tariffa2 = new Tariffa()
            {
                TipoCamera = "Doppia",
                Trattamento = "Pensione completa",
                PeriodoDellaAnno = new DateTime(18 / 9 / 2024),
                Prezzo = 500
            };

            var prenotazione2 = new Prenotazione()
            {
                DataPrenotazione = new DateTime(23 / 7 / 2019),
                Numero = 2,
                Anno = new DateTime(2023),
                PeriodoDiSoggiorno = new DateTime(26 / 6 / 2020),
                Caparra = 400,
                Tariffa = tariffa2
            };

            gestorePrenotazioni.AddPrenotazione(prenotazione1);
            gestorePrenotazioni.AddPrenotazione(prenotazione2);

            foreach (var prenotazione in gestorePrenotazioni.Prenotazioni)
            {
                System.Console.WriteLine(prenotazione);
            }

        }
    }
}
