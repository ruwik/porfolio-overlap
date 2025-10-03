using System.Collections.Generic;
using System.Linq;
using GeekTrust.common;
using GeekTrust.Manager;
using GeekTrust.Model;
using GeekTrust.Response;
using GeekTrust.Wrapper;

namespace GeekTrust.Orchestrator
{
    public class PortfolioOrchestrator
    {
        private MutualFundManager _mutualFundManager;
        private PortfolioManager _portfolioManager;
        private IOutStream _outStream;

        public PortfolioOrchestrator(MutualFundManager mutualFundManager, IOutStream outStream, PortfolioManager portfolioManager)
        {
            _mutualFundManager = mutualFundManager;
            _outStream = outStream;
            _portfolioManager = portfolioManager;
        }

        private void UpdatePortfolio(List<string> portfolio)
        {
            _portfolioManager.UpdatePortfolio(portfolio);
        }

        private CommandResponse AddStock(List<string> args)
        {
            if (args == null || args.Count == 0 || string.IsNullOrWhiteSpace(args[0].Trim()))
            {
                return new CommandResponse(Constants.FundNotFound);
            }
            var fund = args[0].Trim();
            var stockName = string.Join(" ", args.Skip(1));
            return _mutualFundManager.AddStockToFund(fund, stockName);
        }

        private List<CommandResponse> CalculateOverlap(List<string> args)
        {
            if (args == null || args.Count == 0 || string.IsNullOrWhiteSpace(args[0].Trim()))
            {
                return new List<CommandResponse> { new CommandResponse(Constants.FundNotFound) };
            }
            var fund = args[0].Trim();
            return _portfolioManager.CalculateOverlap(_mutualFundManager, fund);
        }

        private void WriteToOutStream(List<CommandResponse> response)
        {
            foreach (var r in response)
            {
                _outStream.WriteToConsole(r.ToString());
            }
        }

        public void ProcessCommands(List<Command> commands)
        {
            var responses = new List<CommandResponse>();
            foreach (var command in commands)
            {
                switch (command.Name)
                {
                    case Constants.CurrentPortfolio:
                        UpdatePortfolio(command.Arguments);
                        break;
                    case Constants.AddStock:
                        var response = AddStock(command.Arguments);
                        if (response.ShouldSendToOutStream())
                        {
                            responses.Add(response);
                        }
                        break;
                    case Constants.CalculateOverlap:
                        responses = responses.Concat(CalculateOverlap(command.Arguments)).ToList();
                        break;
                    case Constants.OverlapPercentage:
                        responses = responses.Concat(CalculateOverlap(command.Arguments)).ToList();
                        break;
                    default:
                        break;
                }
            }
            WriteToOutStream(responses);
        }
    }
}