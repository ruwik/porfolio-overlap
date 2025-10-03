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
                var baseDir = AppContext.BaseDirectory;
                var fundsDataFilePath = Path.Combine(baseDir, "data", "mutual_funds.json");
                if (args == null || args.Length == 0) return;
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
                return;
            }
        }
    }
}
