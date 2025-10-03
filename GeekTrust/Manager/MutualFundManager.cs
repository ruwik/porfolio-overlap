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

        public virtual List<OverlapResponse> CalculateOverlap(List<string> funds, string comparedFundName)
        {
            var emptyResult = new List<OverlapResponse>
            {
                new OverlapResponse(Constants.FundNotFound)
            };

            if (string.IsNullOrEmpty(comparedFundName)) return emptyResult;
            var newFund = Find(comparedFundName.Trim());
            if (newFund == null)  return emptyResult;
            return funds.Select(fund => CalculateOverlap(fund, newFund, comparedFundName)).ToList();
        }

        private OverlapResponse CalculateOverlap(string heldFundName, MutualFund newFund, string comparedFundName )
        {
            var existingFund = Find(heldFundName);
            if (existingFund == null)  return new OverlapResponse(Constants.FundNotFound);
            var overlapPercentage = existingFund.CalculateOverlap(newFund);
            return new OverlapResponse(comparedFundName, heldFundName, overlapPercentage);
        }

        public virtual bool AddStockToFund(string fundName, string stockName)
        {
            var fund = Find(fundName);
            return fund != null && fund.AddStock(stockName);
        }
    }
}