using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace _28._7.Library
{
    public class GestorePrenotazioni
    {
        public List<Prenotazione> Prenotazioni { get; set; } = new List<Prenotazione>();
        public List<Cliente> Clienti { get; set; } = new List<Cliente>();
        public List<Camera> Camere { get; set; } = new List<Camera>();
        public List<Servizio> Servizi { get; set; } = new List<Servizio>();

        public void AddPrenotazione(Prenotazione prenotazione)
        {
            Prenotazioni.Add(prenotazione);
        }

        public Prenotazione SearchPrenotazionePerNumeroEAnno(int numero, DateTime anno)
        {
            foreach (var prenotazione in Prenotazioni)
            {
                if (prenotazione.Numero == numero && prenotazione.Anno == anno)
                    return prenotazione;
            }

            return null;
        }

        public Prenotazione SearchPrenotazionePerNomeECognomeCliente(string nome, string cognome)
        {
            foreach (var clientie in Clienti)
            {
                if (clientie.Nome == nome && clientie.Cognome == cognome)
                    return clientie.Prenotazione;
            }

            return null;
        }

        public Prenotazione SearchPrenotazionePerDataPrenotazione(DateTime dataPrenotazione)
        {
            foreach (var prenotazione in Prenotazioni)
            {
                if (prenotazione.DataPrenotazione == dataPrenotazione)
                    return prenotazione;
            }

            return null;
        }
    }
}
