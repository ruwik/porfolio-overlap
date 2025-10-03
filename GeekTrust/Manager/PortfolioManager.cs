using System.Collections.Generic;
using System.Linq;
using GeekTrust.Response;

namespace GeekTrust.Manager
{
    public class PortfolioManager
    {
        private List<string> _portfolio;

        public virtual void UpdatePortfolio(List<string> portfolio)
        {
            _portfolio = portfolio;
        }

        public virtual List<CommandResponse> CalculateOverlap(MutualFundManager fundManager, string fundName)
        {
            if (_portfolio == null || _portfolio.Count == 0)
            {
                return new List<CommandResponse>();
            }
            var responses = fundManager.CalculateOverlap(_portfolio, fundName);
            return responses.Where(r => r.ShouldSendToOutStream()).ToList();
        }
    }
}