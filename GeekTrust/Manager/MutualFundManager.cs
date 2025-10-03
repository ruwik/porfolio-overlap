using System.Collections.Generic;
using System.Linq;
using GeekTrust.common;
using GeekTrust.Model;
using GeekTrust.Response;

namespace GeekTrust.Manager
{
    public class MutualFundManager
    {
        private readonly List<MutualFund> _funds;

        public MutualFundManager(List<MutualFund> funds)
        {
            _funds = funds;
        }

        private MutualFund Find(string name)
        {
            return _funds.Find(f => f.IsNamed(name));
        }

        public List<OverlapResponse> CalculateOverlap(List<string> funds, string comparedFundName)
        {
            return funds.Select(fund => CalculateOverlap(fund, comparedFundName.Trim())).ToList();
        }

        private OverlapResponse CalculateOverlap(string heldFundName, string comparedFundName)
        {
            var existingFund = Find(heldFundName);
            var newFund = Find(comparedFundName);
            if (existingFund == null || newFund == null) return new OverlapResponse(Constants.FundNotFound);
            var overlapPercentage = existingFund.CalculateOverlap(newFund);
            return new OverlapResponse(comparedFundName, heldFundName, overlapPercentage);
        }

        public bool AddStockToFund(string fundName, string stockName)
        {
            var fund = Find(fundName);
            return fund != null && fund.AddStock(stockName);
        }
    }
}