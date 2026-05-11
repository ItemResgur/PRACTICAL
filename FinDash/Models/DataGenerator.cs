using System;
using System.Collections.Generic;

namespace FinDash.Models
{
    /// <summary>
    /// Helper class for generating mock financial data.
    /// </summary>
    public static class DataGenerator
    {
        /// <summary>
        /// Generates simulated price history for an asset.
        /// </summary>
        /// <param name="startPrice">The initial price of the asset.</param>
        /// <param name="days">Number of days to generate data for.</param>
        /// <param name="seed">Random seed for reproducibility.</param>
        /// <returns>A list of generated price points.</returns>
        public static IReadOnlyList<PricePoint> GeneratePriceHistory(double startPrice, int days = 30, int seed = 42)
        {
            var rng = new Random(seed);
            var result = new List<PricePoint>(days);
            double price = startPrice;
            
            // Generate dates starting from (Today - days) up to Today - 1
            var date = DateTime.Today.AddDays(-days);

            for (int i = 0; i < days; i++)
            {
                // Geometric Brownian Motion (simplified)
                double change = (rng.NextDouble() - 0.48) * 0.03;
                price *= (1 + change);

                result.Add(new PricePoint
                {
                    Date = date.AddDays(i),
                    Price = Math.Round(price, 2),
                    Volume = rng.Next(100_000, 5_000_000)
                });
            }

            return result;
        }
    }
}
