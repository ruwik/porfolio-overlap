using System.Collections.Generic;
using GeekTrust.Manager;
using GeekTrust.Model;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class MutualFundManagerTests
    {
        private MutualFundManager _mutualFundManager;
        private HashSet<string> _stocks = new HashSet<string>();
        private MutualFund _mutualFund;
        private const string FundName = "TEST_FUND";
        private const string TestStock = "TEST_STOCK";

        [SetUp]
        public void Setup()
        {
            var funds = new List<MutualFund>();
            _stocks = new HashSet<string>(){TestStock};
            _mutualFund = new MutualFund(FundName, _stocks);
            funds.Add(_mutualFund);
            _mutualFundManager = new MutualFundManager(funds);
        }

        [Test]
        public void ShouldAddANewStockToFund()
        {
            Assert.IsTrue(_mutualFundManager.AddStockToFund(FundName,"New Stock"));
            Assert.IsTrue(_stocks.Contains("New Stock"));
            Assert.IsTrue(_stocks.Contains(TestStock));
            Assert.AreEqual(2, _stocks.Count);
        }

        [Test]
        public void ShouldAddANewStockToFundAfterRemovingTrailingAndLeadingSpaces()
        {
            Assert.IsTrue(_mutualFundManager.AddStockToFund(FundName," New Stock "));
            Assert.IsTrue(_stocks.Contains("New Stock"));
            Assert.IsTrue(_stocks.Contains(TestStock));
            Assert.AreEqual(2, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddAnAlreadyExistingStock()
        {
            Assert.IsFalse(_mutualFundManager.AddStockToFund(FundName,TestStock));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddAnEmptyStock()
        {
            Assert.IsFalse(_mutualFundManager.AddStockToFund(FundName,""));
            Assert.IsFalse(_stocks.Contains(""));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddANullStock()
        {
            Assert.IsFalse(_mutualFundManager.AddStockToFund(FundName,null));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddStockWhenFundDoesNotExist()
        {
            Assert.IsFalse(_mutualFundManager.AddStockToFund("NON_EXISTING_FUND","New Stock"));
        }

        [Test]
        public void ShouldCalculateOverlapsForTheFunds()
        {
            var secondStocks = new HashSet<string>(){$"{TestStock}1",$"{TestStock}"};
            var secondFund = new MutualFund("Second", secondStocks);
            var funds = new List<MutualFund>(){_mutualFund, secondFund};
            _mutualFundManager = new MutualFundManager(funds);
            var overlap = _mutualFundManager.CalculateOverlap(new List<string>(){FundName}, "Second");
            Assert.AreEqual(1, overlap.Count);
            Assert.AreEqual("Second TEST_FUND 66.67%", overlap[0].ToString());
        }

        [Test]
        public void ShouldCalculateOverlapsAndRoundToTwoDecimalsForTheFunds()
        {
            var secondStocks = new HashSet<string>(){$"{TestStock}1",$"{TestStock}", $"{TestStock}2"};
            var secondFund = new MutualFund("Second", secondStocks);
            var funds = new List<MutualFund>(){_mutualFund, secondFund};
            _mutualFundManager = new MutualFundManager(funds);
            var overlap = _mutualFundManager.CalculateOverlap(new List<string>(){FundName}, "Second");
            Assert.AreEqual(1, overlap.Count);
            Assert.AreEqual("Second TEST_FUND 50.00%", overlap[0].ToString());
        }

        [Test]
        public void ShouldReturnErrorWhenFundIsNotFound()
        {
            var overlap = _mutualFundManager.CalculateOverlap(new List<string>(){FundName}, "Second");
            Assert.AreEqual(1, overlap.Count);
            Assert.AreEqual("FUND_NOT_FOUND", overlap[0].ToString());

            overlap = _mutualFundManager.CalculateOverlap(new List<string>(){"Second"}, FundName);
            Assert.AreEqual(1, overlap.Count);
            Assert.AreEqual("FUND_NOT_FOUND", overlap[0].ToString());
        }

        [Test]
        public void ShouldCalculateOverlapsAndRoundToTwoDecimalsForMultiplePortfolioFunds()
        {
            var secondStocks = new HashSet<string>(){$"{TestStock}1",$"{TestStock}", $"{TestStock}2"};
            var secondFund = new MutualFund("Second", secondStocks);
            var thirdStocks = new HashSet<string>(){$"{TestStock}1",$"{TestStock}", $"{TestStock}3"};
            var thirdFund = new MutualFund("Third", thirdStocks);
            var funds = new List<MutualFund>(){_mutualFund, secondFund, thirdFund};
            _mutualFundManager = new MutualFundManager(funds);
            var overlap = _mutualFundManager.CalculateOverlap(new List<string>(){FundName, "Second"}, "third");
            Assert.AreEqual(2, overlap.Count);
            Assert.AreEqual("third TEST_FUND 50.00%", overlap[0].ToString());
            Assert.AreEqual("third Second 66.67%", overlap[1].ToString());
        }
    }
}