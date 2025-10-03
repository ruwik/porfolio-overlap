using System.Collections.Generic;
using GeekTrust.common;
using GeekTrust.Orchestrator;
using GeekTrust.Manager;
using GeekTrust.Model;
using GeekTrust.Response;
using GeekTrust.Wrapper;
using Moq;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class PortfolioOrchestratorTests
    {
        private Mock<MutualFundManager> _mockFundManager;
        private Mock<PortfolioManager> _mockPortfolioManager;
        private Mock<IOutStream> _mockOutStream;
        private PortfolioOrchestrator _orchestrator;

        [SetUp]
        public void Setup()
        {
            _mockFundManager = new Mock<MutualFundManager>(new List<MutualFund>());
            _mockPortfolioManager = new Mock<PortfolioManager>();
            _mockOutStream = new Mock<IOutStream>();
            _orchestrator = new PortfolioOrchestrator(_mockFundManager.Object, _mockOutStream.Object, _mockPortfolioManager.Object);
        }

        [Test]
        public void ShouldUpdatePortfolioOnCurrentPortfolioCommand()
        {
            var commands = new List<Command>
            {
                new Command("CURRENT_PORTFOLIO", new List<string>{ "A", "B", "C" })
            };

            _orchestrator.ProcessCommands(commands);

            _mockPortfolioManager.Verify(pm => pm.UpdatePortfolio(It.Is<List<string>>(l => l.Count == 3 && l[0] == "A" && l[1] == "B" && l[2] == "C")), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void ShouldAddStockOnAddStockCommand()
        {
            var commands = new List<Command>
            {
                new Command("ADD_STOCK", new List<string>{ "FUND_X", "INFY", "TECH" })
            };

            _mockFundManager
                .Setup(m => m.AddStockToFund("FUND_X", "INFY TECH"))
                .Returns(new CommandResponse());
            _orchestrator.ProcessCommands(commands);

            _mockFundManager.Verify(m => m.AddStockToFund("FUND_X", "INFY TECH"), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void ShouldAddStockOnAddStockCommandWithMultipleSpaces()
        {
            var commands = new List<Command>
            {
                new Command("ADD_STOCK", new List<string>{ "FUND_X", "INFY", "", "TECH" })
            };

            _mockFundManager
                .Setup(m => m.AddStockToFund("FUND_X", "INFY  TECH"))
                .Returns(new CommandResponse());
            _orchestrator.ProcessCommands(commands);

            _mockFundManager.Verify(m => m.AddStockToFund("FUND_X", "INFY  TECH"), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole(It.IsAny<string>()), Times.Never);
        }
        [Test]
        public void ShouldPrintFundNotFoundWhenFundDoesNotExist()
        {
            var commands = new List<Command>
            {
                new Command("ADD_STOCK", new List<string>{ "FUND_X", "INFY", "", "TECH" })
            };

            _mockFundManager
                .Setup(m => m.AddStockToFund("FUND_X", "INFY  TECH"))
                .Returns(new CommandResponse(Constants.FundNotFound));
            _orchestrator.ProcessCommands(commands);

            _mockFundManager.Verify(m => m.AddStockToFund("FUND_X", "INFY  TECH"), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole(Constants.FundNotFound), Times.Once);
        }

        [Test]
        public void ShouldCalculateOverlapAndWriteOutputs()
        {
            var commands = new List<Command>
            {
                new Command("CURRENT_PORTFOLIO", new List<string>{ "F1" }),
                new Command("CALCULATE_OVERLAP", new List<string>{ "NEW" })
            };

            var responses = new List<CommandResponse>
            {
                new CommandResponse("FUND_NOT_FOUND"),
                new CommandResponse("NEW", "F1", 10m)
            };

            _mockPortfolioManager
                .Setup(pm => pm.CalculateOverlap(_mockFundManager.Object, "NEW"))
                .Returns(responses);

            _orchestrator.ProcessCommands(commands);

            _mockOutStream.Verify(x => x.WriteToConsole("FUND_NOT_FOUND"), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole("NEW F1 10.00%"), Times.Once);
        }

        [Test]
        public void ShouldAccumulateResponsesAcrossMultipleCalculateOverlapCommands()
        {
            var commands = new List<Command>
            {
                new Command("CURRENT_PORTFOLIO", new List<string>{ "F1" }),
                new Command("CALCULATE_OVERLAP", new List<string>{ "N1" }),
                new Command("CALCULATE_OVERLAP", new List<string>{ "N2" })
            };

            _mockPortfolioManager
                .Setup(pm => pm.CalculateOverlap(_mockFundManager.Object, "N1"))
                .Returns(new List<CommandResponse> { new CommandResponse("N1", "F1", 5m) });

            _mockPortfolioManager
                .Setup(pm => pm.CalculateOverlap(_mockFundManager.Object, "N2"))
                .Returns(new List<CommandResponse> { new CommandResponse("N2", "F1", 8m) });

            _orchestrator.ProcessCommands(commands);

            _mockOutStream.Verify(x => x.WriteToConsole("N1 F1 5.00%"), Times.Once);
            _mockOutStream.Verify(x => x.WriteToConsole("N2 F1 8.00%"), Times.Once);
        }

        [Test]
        public void ShouldIgnoreUnknownCommands()
        {
            var commands = new List<Command>
            {
                new Command("UNKNOWN", new List<string>{ "X" })
            };

            _orchestrator.ProcessCommands(commands);

            _mockPortfolioManager.Verify(pm => pm.UpdatePortfolio(It.IsAny<List<string>>()), Times.Never);
            _mockFundManager.Verify(m => m.AddStockToFund(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockPortfolioManager.Verify(pm => pm.CalculateOverlap(It.IsAny<MutualFundManager>(), It.IsAny<string>()), Times.Never);
            _mockOutStream.Verify(x => x.WriteToConsole(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void ShouldPrintFundNotFoundWhenAddStockHasNoArgs()
        {
            var commands = new List<Command>
            {
                new Command("ADD_STOCK", new List<string>())
            };

            _orchestrator.ProcessCommands(commands);

            _mockOutStream.Verify(x => x.WriteToConsole(Constants.FundNotFound), Times.Once);
            _mockFundManager.Verify(m => m.AddStockToFund(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void ShouldPrintFundNotFoundWhenCalculateOverlapHasNoArgs()
        {
            var commands = new List<Command>
            {
                new Command("CALCULATE_OVERLAP", new List<string>())
            };

            _orchestrator.ProcessCommands(commands);

            _mockOutStream.Verify(x => x.WriteToConsole(Constants.FundNotFound), Times.Once);
            _mockPortfolioManager.Verify(pm => pm.CalculateOverlap(It.IsAny<MutualFundManager>(), It.IsAny<string>()), Times.Never);
        }
    }
}


