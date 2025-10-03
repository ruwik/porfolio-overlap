using System;
using System.Collections.Generic;
using System.Linq;
using GeekTrust.common;

namespace GeekTrust.Model
{
    public class MutualFund
    {
        private readonly string _name;
        private readonly HashSet<string> _stocks;

        public MutualFund(string name, HashSet<string> stocks)
        {
            _name = name;
            _stocks = stocks;
        }

        public bool IsNamed(string name)
        {
            return string.Equals(_name, name.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public decimal CalculateOverlap(MutualFund other)
        {
            if(other == null) return 0;
            var totalStocks = _stocks.Count + other._stocks.Count;
            if (totalStocks == 0) return 0;
            var overlappedStocks = _stocks.Intersect(other._stocks, StringComparer.OrdinalIgnoreCase);
            double overlapPercent =  (Constants.OverlappingFactor * overlappedStocks.Count() / totalStocks) * 100;
            return Math.Round((decimal) overlapPercent, 2, MidpointRounding.AwayFromZero);
        }

        public bool AddStock(string stock)
        {
            return !string.IsNullOrEmpty(stock) && _stocks.Add(stock.Trim());
        }
    }
}