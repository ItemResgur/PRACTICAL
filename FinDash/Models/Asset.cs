namespace FinDash.Models
{
    /// <summary>
    /// Represents a financial asset.
    /// </summary>
    public class Asset
    {
        /// <summary>
        /// Gets or sets the name of the asset.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the symbol of the asset.
        /// </summary>
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the starting price for data generation.
        /// </summary>
        public double StartPrice { get; set; }
    }
}
