using GeekTrust.Response;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class OverlapResponseTests
    {
        [Test]
        public void ShouldReturnFalseForShouldSendToOutStreamWhenOverlapPercentIsZero()
        {
            var overlapResponse = new OverlapResponse("newFund", "existingFund", 0);
            Assert.IsFalse(overlapResponse.ShouldSendToOutStream());
        }

        [Test]
        public void ShouldReturnTrueShouldSendToOutStreamWhenResponseHasError()
        {
            var overlapResponse = new OverlapResponse("error");
            Assert.IsTrue(overlapResponse.ShouldSendToOutStream());
        }

        [Test]
        public void ShouldReturnTrueForShouldSendToOutStreamWhenResponseHasNoErrorAndOverlapPercentIsNotZero()
        {
            var overlapResponse = new OverlapResponse("newFund", "existingFund", 10);
            Assert.IsTrue(overlapResponse.ShouldSendToOutStream());
        }
    }
}