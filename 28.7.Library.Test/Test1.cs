namespace _28._7.Library.Test
{
    [TestClass]
    public sealed class Test1
    {
        //Test_SearchPrenotazionePerNumeroEAnno

        [TestMethod]
        public void Test_SearchPrenotazionePerNumeroEAnnoIsNull()
        {
            var gestorePrenotazioni = new GestorePrenotazioni();
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerNumeroEAnno(12, new DateTime(2022)));
        }

        [TestMethod]
        public void Test_SearchPrenotazionePerNumeroEAnnoIsNullConListaPrenotazioniPiena()
        {
            var gestorePrenotazioni = Variabili();
            
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerNumeroEAnno(12, new DateTime(2022)));
        }

        //Test_SearchPrenotazionePerNomeECognomeCliente

        [TestMethod]
        public void Test_SearchPrenotazionePerNomeECognomeClienteIsNull()
        {
            var gestorePrenotazioni = new GestorePrenotazioni();
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerNomeECognomeCliente("Mario" , "Rossi"));
        }

        [TestMethod]
        public void Test_SearchPrenotazionePerNomeECognomeClienteIsNullConListaPrenotazioniPiena()
        {
            var gestorePrenotazioni = Variabili();
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerNomeECognomeCliente("Mario", "Rossi"));
        }

        //Test_SearchPrenotazionePerDataPrenotazione

        [TestMethod]
        public void Test_SearchPrenotazionePerDataPrenotazioneIsNull()
        {
            var gestorePrenotazioni = Variabili();
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerDataPrenotazione(DateTime.Today));
        }

        [TestMethod]
        public void Test_SearchPrenotazionePerDataPrenotazioneIsNullConListaPrenotazioniPiena()
        {
            var gestorePrenotazioni = new GestorePrenotazioni();
            Assert.IsNull(gestorePrenotazioni.SearchPrenotazionePerDataPrenotazione(DateTime.Today));
        }

        //Test dei Set della classe Tariffa

        [TestMethod]
        public void Test_SetTipoCameraDellaTariffaThrowNewException()
        {
            var tariffa = new Tariffa();
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => tariffa.TipoCamera = "Tripla");
        }

        [TestMethod]
        public void Test_SetTrattamentoDellaTariffaThrowNewException()
        {
            var tariffa = new Tariffa();
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => tariffa.Trattamento = "Mega pensione");
        }

        //Test dei Set della classe Camera

        [TestMethod]
        public void Test_SetTipologiaDellaCameraThrowNewException()
        {
            var camera = new Camera();
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => camera.Tipologia = "Quadrupla");
        }

        //VARAIBILI

        public GestorePrenotazioni Variabili()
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

            return gestorePrenotazioni;
        }
    }
}
