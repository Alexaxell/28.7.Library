using System;

namespace _28._7.Library
{
    public class Camera
    {
        private string _tipologia;

        public int Numero { get; set; }
        public string Descrizione { get; set; }

        public string Tipologia
        {
            get
            {
                return _tipologia;
            }
            set
            {
                if (value.ToLower() == "singola" || value.ToLower() == "doppia")
                    _tipologia = value;
                else
                    throw new ArgumentException("Il tipo di camera deve essere necessariamente singola o doppia.");
            }
        }
    }
}