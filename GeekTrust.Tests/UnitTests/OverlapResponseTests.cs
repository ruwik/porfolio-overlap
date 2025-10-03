using GeekTrust.Response;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class CommandResponseTests
    {
        [Test]
        public void ShouldReturnFalseForShouldSendToOutStreamWhenOverlapPercentIsZero()
        {
            var commandResponse = new CommandResponse("newFund", "existingFund", 0);
            Assert.IsFalse(commandResponse.ShouldSendToOutStream());
        }

        [Test]
        public void ShouldReturnTrueShouldSendToOutStreamWhenResponseHasError()
        {
            var commandResponse = new CommandResponse("error");
            Assert.IsTrue(commandResponse.ShouldSendToOutStream());
        }

        [Test]
        public void ShouldReturnTrueForShouldSendToOutStreamWhenResponseHasNoErrorAndOverlapPercentIsNotZero()
        {
            var commandResponse = new CommandResponse("newFund", "existingFund", 10);
            Assert.IsTrue(commandResponse.ShouldSendToOutStream());
        }
        [Test]
        public void ShouldReturnFalseWhenCreatedWithNoData()
        {
            var commandResponse = new CommandResponse();
            Assert.IsFalse(commandResponse.ShouldSendToOutStream());
        }
    }
}