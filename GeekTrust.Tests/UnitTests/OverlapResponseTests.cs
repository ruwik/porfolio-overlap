using GeekTrust.Response;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class OverlapResponseTests
    {
        [Test]
        public void ShouldReturnFalseForHasOverLapWhenOverlapPercentIsZero()
        {
            var overlapResponse = new OverlapResponse("newFund", "existingFund", 0);
            Assert.IsFalse(overlapResponse.HasOverlap());
        }

        [Test]
        public void ShouldReturnFalseForHasOverLapWhenResponseHasError()
        {
            var overlapResponse = new OverlapResponse("error");
            Assert.IsFalse(overlapResponse.HasOverlap());
        }

        [Test]
        public void ShouldReturnTrueForHasOverLapWhenResponseHasNoErrorAndOverlapPercentIsNotZero()
        {
            var overlapResponse = new OverlapResponse("newFund", "existingFund", 10);
            Assert.IsTrue(overlapResponse.HasOverlap());
        }
    }
}