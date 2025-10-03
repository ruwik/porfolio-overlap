using System.Collections.Generic;
using GeekTrust.Model;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class MutualFundTests
    {
        private HashSet<string> _stocks = new HashSet<string>();
        private MutualFund _mutualFund;
        private const string Name = "TEST_FUND";
        private const string TestStock = "TEST_STOCK";

        [SetUp]
        public void Setup()
        {
            _stocks = new HashSet<string>() { TestStock };
            _mutualFund = new MutualFund(Name, _stocks);
        }

        [Test]
        public void ShouldReturnTrueWhenIsNamedCalledWithCorrectName()
        {
            Assert.IsTrue(_mutualFund.IsNamed(Name));
        }

        [Test]
        public void ShouldReturnTrueWhenIsNamedCalledWithCorrectNameButHasExtraSpaces()
        {
            Assert.IsTrue(_mutualFund.IsNamed($" {Name} "));
        }

        [Test]
        public void ShouldReturnTrueWhenIsNamedCalledWithCorrectNameButDifferentCase()
        {
            var name = Name.ToLower();
            Assert.IsTrue(_mutualFund.IsNamed(name));
        }

        [Test]
        public void ShouldReturnFalseWhenIsNamedCalledWithIncorrectName()
        {
            Assert.IsFalse(_mutualFund.IsNamed("name"));
        }

        [Test]
        public void ShouldAddANewStockToFund()
        {
            Assert.IsTrue(_mutualFund.AddStock("New Stock"));
            Assert.IsTrue(_stocks.Contains("New Stock"));
            Assert.IsTrue(_stocks.Contains(TestStock));
            Assert.AreEqual(2, _stocks.Count);
        }

        [Test]
        public void ShouldAddANewStockToFundAfterRemovingTrailingAndLeadingSpaces()
        {
            Assert.IsTrue(_mutualFund.AddStock(" New Stock "));
            Assert.IsTrue(_stocks.Contains("New Stock"));
            Assert.IsTrue(_stocks.Contains(TestStock));
            Assert.AreEqual(2, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddAnAlreadyExistingStock()
        {
            Assert.IsFalse(_mutualFund.AddStock(TestStock));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddAnEmptyStock()
        {
            Assert.IsFalse(_mutualFund.AddStock(""));
            Assert.IsFalse(_stocks.Contains(""));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldNotAddANullStock()
        {
            Assert.IsFalse(_mutualFund.AddStock(null));
            Assert.AreEqual(1, _stocks.Count);
        }

        [Test]
        public void ShouldCalculateNonZeroOverlapWhenFundsHasCommonStock()
        {
            var otherFundStocks = new HashSet<string>() { TestStock, $"{TestStock}1" };
            var other = new MutualFund("first", otherFundStocks);
            var overlap = _mutualFund.CalculateOverlap(other);
            Assert.AreEqual(66.67, overlap);
        }

        [Test]
        public void ShouldCalculateZeroOverlapWhenOneFundIsNull()
        {
            var overlap = _mutualFund.CalculateOverlap(null);
            Assert.AreEqual(0.0, overlap);
        }

        [Test]
        public void ShouldCalculateZeroOverlapWhenTotalNumberOfStocksIsZero()
        {
            var stocks = new HashSet<string>() { };
            var firstFund = new MutualFund("first", stocks);
            var secondFund = new MutualFund("second", stocks);
            var overlap = firstFund.CalculateOverlap(secondFund);
            Assert.AreEqual(0.0, overlap);
        }

        [Test]
        public void ShouldCalculateZeroOverlapWhenThereAreNoOverlappingStocks()
        {
            var otherFundStocks = new HashSet<string>() { $"{TestStock}1" };
            var other = new MutualFund("first", otherFundStocks);
            var overlap = _mutualFund.CalculateOverlap(other);
            Assert.AreEqual(0.0, overlap);
        }

        [Test]
        public void ShouldProduceDifferentHashCodesWhenNameOrStocksDiffer()
        {
            var baseStocks = new HashSet<string>() { "A", "B" };
            var first = new MutualFund("FUND", new HashSet<string>(baseStocks));
            var differentName = new MutualFund("OTHER", new HashSet<string>(baseStocks));
            var differentStocks = new MutualFund("FUND", new HashSet<string>() { "A", "C" });

            Assert.IsFalse(first.Equals(differentName));
            Assert.IsFalse(first.Equals(differentStocks));
            Assert.AreNotEqual(first.GetHashCode(), differentName.GetHashCode());
            Assert.AreNotEqual(first.GetHashCode(), differentStocks.GetHashCode());
        }

        [Test]
        public void ShouldReturnFalseWhenEqualsIsComparedAgainstNull()
        {
            var stocks1 = new HashSet<string>() { "A", "B" };
            var first = new MutualFund("SAME", stocks1);

            Assert.IsFalse(first.Equals(null));
        }
    }
}