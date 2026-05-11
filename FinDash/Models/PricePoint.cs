using System;

namespace FinDash.Models
{
    /// <summary>
    /// Represents a single point in the price history.
    /// </summary>
    public class PricePoint
    {
        /// <summary>
        /// Gets or sets the date of the price point.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the closing price for the date.
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// Gets or sets the trading volume for the date.
        /// </summary>
        public long Volume { get; set; }
    }
}
