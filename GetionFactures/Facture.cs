using System;

namespace GetionFactures
{
    public class Facture
    {
        public string Numero { get; set; }
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        public string Devise { get; set; }
        public int DelaiPaiement { get; set; }
        public string MoyenPaiement { get; set; }
        public string Observation { get; set; }
    }
}