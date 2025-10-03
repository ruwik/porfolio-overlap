using System;
using System.IO;
using GeekTrust.Deserlization;
using GeekTrust.Manager;
using GeekTrust.Orchestrator;
using GeekTrust.Wrapper;

namespace GeekTrust
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                IFileWrapper fileWrapper = new FileWrapper();
                var fundsDataFilePath = "./data/mutual_funds.json";
                var inputFilePath = args[0];
                var mutualFunds = FundsDeserializer.Deserialize(fileWrapper, fundsDataFilePath);
                var commands = CommandsDeserializer.Deserialize(fileWrapper, inputFilePath);
                var mutualFundManager = new MutualFundManager(mutualFunds);
                var outStream = new OutStream();
                var portfolioManager = new PortfolioManager();
                var portfolioOrchestrator = new PortfolioOrchestrator(mutualFundManager, outStream, portfolioManager);
                portfolioOrchestrator.ProcessCommands(commands);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
