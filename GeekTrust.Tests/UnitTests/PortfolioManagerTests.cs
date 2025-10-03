using System.Collections.Generic;
using GeekTrust.Manager;
using GeekTrust.Response;
using Moq;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class PortfolioManagerTests
    {
        private PortfolioManager _portfolioManager;
        private Mock<MutualFundManager> _mockFundManager;

        [SetUp]
        public void Setup()
        {
            _portfolioManager = new PortfolioManager();
            _mockFundManager = new Mock<MutualFundManager>(new List<GeekTrust.Model.MutualFund>());
        }

        [Test]
        public void ShouldUpdatePortfolioAndDelegateToMutualFundManager()
        {
            var portfolio = new List<string> { "FUND_A", "FUND_B" };
            _portfolioManager.UpdatePortfolio(portfolio);

            var mfResponses = new List<CommandResponse>
            {
                new CommandResponse("NEW", "FUND_A", 10m),
                new CommandResponse("NEW", "FUND_B", 0m)
            };
            _mockFundManager
                .Setup(m => m.CalculateOverlap(It.IsAny<List<string>>(), "NEW"))
                .Returns(mfResponses);

            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "NEW");

            Assert.AreEqual(1, result.Count);
            _mockFundManager.Verify(m => m.CalculateOverlap(It.Is<List<string>>(l => l.Count == 2 && l[0] == "FUND_A" && l[1] == "FUND_B"), "NEW"), Times.Once);
        }

        [Test]
        public void ShouldIncludeErrorResponses()
        {
            _portfolioManager.UpdatePortfolio(new List<string> { "FUND_X" });

            var mfResponses = new List<CommandResponse>
            {
                new CommandResponse("FUND_NOT_FOUND")
            };
            _mockFundManager
                .Setup(m => m.CalculateOverlap(It.IsAny<List<string>>(), "ANY"))
                .Returns(mfResponses);

            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "ANY");

            Assert.AreEqual(1, result.Count);
        }

        [Test]
        public void ShouldExcludeZeroOverlapOnlyResponses()
        {
            _portfolioManager.UpdatePortfolio(new List<string> { "F1", "F2" });

            var mfResponses = new List<CommandResponse>
            {
                new CommandResponse("N", "F1", 0m),
                new CommandResponse("N", "F2", 0m)
            };
            _mockFundManager
                .Setup(m => m.CalculateOverlap(It.IsAny<List<string>>(), "N"))
                .Returns(mfResponses);

            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "N");

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldHandleAllKindsOfResponses()
        {
            _portfolioManager.UpdatePortfolio(new List<string> { "F1", "F2" });

            var mfResponses = new List<CommandResponse>
            {
                new CommandResponse("N", "F1", 0m),
                new CommandResponse("N", "F2", 0m),
                new CommandResponse("FUND_NOT_FOUND"),
                new CommandResponse("N", "F3", 10m)
            };
            _mockFundManager
                .Setup(m => m.CalculateOverlap(It.IsAny<List<string>>(), "N"))
                .Returns(mfResponses);

            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "N");

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("FUND_NOT_FOUND", result[0].ToString());
            Assert.AreEqual("N F3 10.00%", result[1].ToString());
        }

        [Test]
        public void ShouldReturnEmptyWhenPortfolioNotInitialized()
        {
            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "ANY");

            Assert.AreEqual(0, result.Count);
            _mockFundManager.Verify(m => m.CalculateOverlap(It.IsAny<List<string>>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void ShouldReturnEmptyWhenPortfolioIsEmpty()
        {
            _portfolioManager.UpdatePortfolio(new List<string>());

            var result = _portfolioManager.CalculateOverlap(_mockFundManager.Object, "ANY");

            Assert.AreEqual(0, result.Count);
            _mockFundManager.Verify(m => m.CalculateOverlap(It.IsAny<List<string>>(), It.IsAny<string>()), Times.Never);
        }
    }
}


