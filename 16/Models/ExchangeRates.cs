using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class ExchangeRates
    {
        public string Base { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}
