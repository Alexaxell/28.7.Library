using System;

namespace _28._7.Library
{
    public class Tariffa
    {
        private string _tipoCamera;
        private string _trattamento;

        public string TipoCamera
        {
            get
            {
                return _tipoCamera;
            }
            set
            {
                if (value.ToLower() == "singola" || value.ToLower() == "doppia")
                    _tipoCamera = value;
                else
                    throw new ArgumentException("Il tipo di camera deve essere necessariamente singola o doppia.");
            }
        }

        public string Trattamento
        {
            get
            {
                return _trattamento;
            }
            set
            {
                if (value.ToLower().Trim() == "mezza pensione" ||
                    value.ToLower().Trim() == "pensione completa" ||
                    value.ToLower().Trim() == "pernottamento con prima colazione")
                    _trattamento = value;
                else
                    throw new ArgumentException("Il trattamento deve essere necessariamente mezza pensione, pensione complta o pernottamento con prima colazione.");
            }
        }

        public DateTime PeriodoDellaAnno { get; set; }
        public int Prezzo { get; set; }

        public override string ToString()
        {
            return $"Tipo camera: {TipoCamera} | " +
                   $"Trattamento: {Trattamento} | " +
                   $"Periodo dell'anno: {PeriodoDellaAnno} | " +
                   $"Prezzo: {Prezzo}";
        }
    }
}