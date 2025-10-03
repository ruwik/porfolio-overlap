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

        private bool FundExists(string name)
        {
            var fundName = name.Trim();
            return !string.IsNullOrEmpty(fundName) && Find(fundName) != null;
        }

        public virtual List<CommandResponse> CalculateOverlap(List<string> funds, string comparedFundName)
        {
            var emptyResult = new List<CommandResponse>
            {
                new CommandResponse(Constants.FundNotFound)
            };
            if (!FundExists(comparedFundName)) return emptyResult;
            return funds.Select(fund => CalculateOverlap(fund, comparedFundName)).ToList();
        }

        private CommandResponse CalculateOverlap(string heldFundName, string comparedFundName)
        {
            var existingFund = Find(heldFundName);
            var newFund = Find(comparedFundName);
            if (existingFund == null || newFund == null) return new CommandResponse(Constants.FundNotFound);
            var overlapPercentage = existingFund.CalculateOverlap(newFund);
            return new CommandResponse(comparedFundName, heldFundName, overlapPercentage);
        }

        public virtual CommandResponse AddStockToFund(string fundName, string stockName)
        {
            if(!FundExists(fundName)) return new CommandResponse(Constants.FundNotFound);
            var fund = Find(fundName);
            fund.AddStock(stockName);
            return new CommandResponse();
        }
    }
}