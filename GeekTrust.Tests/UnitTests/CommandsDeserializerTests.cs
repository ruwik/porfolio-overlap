using System.Collections.Generic;
using GeekTrust.Deserlization;
using GeekTrust.Wrapper;
using Moq;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class CommandsDeserializerTests
    {
        private Mock<IFileWrapper> _mockFileWrapper;
        private const string Path = "input.txt";

        [SetUp]
        public void Setup()
        {
            _mockFileWrapper = new Mock<IFileWrapper>();
        }

        [Test]
        public void ShouldReturnEmptyListWhenFileContentIsNull()
        {
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns((string)null);

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldReturnEmptyListWhenFileContentIsEmpty()
        {
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns("");

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldParseValidCommandsWithArguments()
        {
            var input = "CURRENT_PORTFOLIO HDFC_BANK ICICI_BANK\nADD_STOCK HDFC_BANK TCS\nCALCULATE_OVERLAP HDFC_BANK ICICI_PRU";
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns(input);

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(3, result.Count);

            Assert.AreEqual("CURRENT_PORTFOLIO", result[0].Name);
            CollectionAssert.AreEqual(new List<string> { "HDFC_BANK", "ICICI_BANK" }, result[0].Arguments);

            Assert.AreEqual("ADD_STOCK", result[1].Name);
            CollectionAssert.AreEqual(new List<string> { "HDFC_BANK", "TCS" }, result[1].Arguments);

            Assert.AreEqual("CALCULATE_OVERLAP", result[2].Name);
            CollectionAssert.AreEqual(new List<string> { "HDFC_BANK", "ICICI_PRU" }, result[2].Arguments);
        }

        [Test]
        public void ShouldIgnoreInvalidCommandsAndBlankLines()
        {
            var input = "\n  INVALID_CMD ABC DEF  \n CURRENT_PORTFOLIO  ABC  \n   \nADD_STOCK XYZ PQR\nUNKNOWN\n";
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns(input);

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("CURRENT_PORTFOLIO", result[0].Name);
            CollectionAssert.AreEqual(new List<string> { "ABC" }, result[0].Arguments);
            Assert.AreEqual("ADD_STOCK", result[1].Name);
            CollectionAssert.AreEqual(new List<string> { "XYZ", "PQR" }, result[1].Arguments);
        }

        [Test]
        public void ShouldTrimEachLineAndCommandName()
        {
            var input = "  CURRENT_PORTFOLIO   A   B   \n  ADD_STOCK   FUND   STOCK   ";
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns(input);

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("CURRENT_PORTFOLIO", result[0].Name);
            CollectionAssert.AreEqual(new List<string> { "A", "B" }, result[0].Arguments);
            Assert.AreEqual("ADD_STOCK", result[1].Name);
            CollectionAssert.AreEqual(new List<string> { "FUND", "STOCK" }, result[1].Arguments);
        }

        [Test]
        public void ShouldHandleWindowsCrLfLineEndings()
        {
            var input = "CURRENT_PORTFOLIO A B\r\nADD_STOCK X Y\r\nCALCULATE_OVERLAP A X";
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns(input);

            var result = CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual("CURRENT_PORTFOLIO", result[0].Name);
            Assert.AreEqual("ADD_STOCK", result[1].Name);
            Assert.AreEqual("CALCULATE_OVERLAP", result[2].Name);
        }

        [Test]
        public void ShouldVerifyFileWrapperCalledWithCorrectPath()
        {
            var input = "CURRENT_PORTFOLIO A";
            _mockFileWrapper.Setup(x => x.ReadAllText(Path)).Returns(input);

            CommandsDeserializer.Deserialize(_mockFileWrapper.Object, Path);

            _mockFileWrapper.Verify(x => x.ReadAllText(Path), Times.Once);
        }
    }
}


