using System;
using System.Collections.Generic;
using GeekTrust.Deserlization;
using GeekTrust.Model;
using GeekTrust.Wrapper;
using Moq;
using NUnit.Framework;

namespace GeekTrust.Tests
{
    public class FundsDeserializerTests
    {
        private const string ValidJsonPath = "valid_path.json";
        private const string InvalidJsonPath = "invalid_path.json";
        private const string EmptyJsonPath = "empty_path.json";
        private Mock<IFileWrapper> _mockFileWrapper;

        [SetUp]
        public void Setup()
        {
            _mockFileWrapper = new Mock<IFileWrapper>();
        }

        [Test]
        public void ShouldDeserializeValidJsonWithMultipleFunds()
        {
            var validJson = @"{
                ""funds"": [
                    {
                        ""name"": ""Fund1"",
                        ""stocks"": [""Stock1"", ""Stock2"", ""Stock3""]
                    },
                    {
                        ""name"": ""Fund2"",
                        ""stocks"": [""Stock4"", ""Stock5""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(validJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(2, result.Count);
            var mutualFund = new MutualFund("Fund1", new HashSet<string> {"Stock1", "Stock2", "Stock3"});
            Assert.AreEqual(mutualFund, result[0]);
            mutualFund = new MutualFund("Fund2", new HashSet<string> {"Stock4", "Stock5"});
            Assert.AreEqual(mutualFund, result[1]);
        }

        [Test]
        public void ShouldDeserializeValidJsonWithSingleFund()
        {
            var validJson = @"{
                ""funds"": [
                    {
                        ""name"": ""SingleFund"",
                        ""stocks"": [""Stock1"", ""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(validJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("SingleFund", new HashSet<string>{"Stock1", "Stock2"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldDeserializeValidJsonWithEmptyStocksArray()
        {
            var validJson = @"{
                ""funds"": [
                    {
                        ""name"": ""EmptyFund"",
                        ""stocks"": []
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(validJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("EmptyFund", new HashSet<string>());
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldDeserializeValidJsonWithFundsHavingSpacesInNames()
        {
            var validJson = @"{
                ""funds"": [
                    {
                        ""name"": "" Fund With Spaces "",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(validJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("Fund With Spaces", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldReturnEmptyListWhenFileContentIsNull()
        {
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns((string)null);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldReturnEmptyListWhenFileContentIsEmpty()
        {
            _mockFileWrapper.Setup(x => x.ReadAllText(EmptyJsonPath)).Returns("");

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, EmptyJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldReturnEmptyListWhenJsonIsInvalid()
        {
            var invalidJson = "invalid json content";
            _mockFileWrapper.Setup(x => x.ReadAllText(InvalidJsonPath)).Returns(invalidJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, InvalidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldReturnEmptyListWhenFundsPropertyIsNull()
        {
            var jsonWithNullFunds = @"{
                ""funds"": null
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithNullFunds);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldReturnEmptyListWhenFundsPropertyIsMissing()
        {
            var jsonWithoutFunds = @"{
                ""otherProperty"": ""value""
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithoutFunds);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldSkipInvalidFundsAndContinueProcessing()
        {
            var jsonWithInvalidFund = @"{
                ""funds"": [
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock1""]
                    },
                    {
                        ""invalidProperty"": ""invalid""
                    },
                    {
                        ""name"": ""AnotherValidFund"",
                        ""stocks"": [""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithInvalidFund);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(2, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
            mutualFund = new MutualFund("AnotherValidFund", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[1]);
        }

        [Test]
        public void ShouldHandleFundWithMissingNameProperty()
        {
            var jsonWithMissingName = @"{
                ""funds"": [
                    {
                        ""stocks"": [""Stock1""]
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithMissingName);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithMissingStocksProperty()
        {
            var jsonWithMissingStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithoutStocks""
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithMissingStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleExceptionDuringFileRead()
        {
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Throws(new Exception("File read error"));

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldHandleEmptyFundsArray()
        {
            var jsonWithEmptyFundsArray = @"{
                ""funds"": []
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithEmptyFundsArray);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldHandleFundWithNullName()
        {
            var jsonWithNullName = @"{
                ""funds"": [
                    {
                        ""name"": null,
                        ""stocks"": [""Stock1""]
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithNullName);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithNullStocks()
        {
            var jsonWithNullStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithNullStocks"",
                        ""stocks"": null
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithNullStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(2, result.Count);
            var mutualFund = new MutualFund("FundWithNullStocks", new HashSet<string>{});
            Assert.AreEqual(mutualFund, result[0]);
            mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[1]);
        }

        [Test]
        public void ShouldHandleFundWithNonArrayStocks()
        {
            var jsonWithNonArrayStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithNonArrayStocks"",
                        ""stocks"": ""not an array""
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithNonArrayStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(2, result.Count);
            var mutualFund = new MutualFund("FundWithNonArrayStocks", new HashSet<string>{});
            Assert.AreEqual(mutualFund, result[0]);
            mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[1]);
        }

        [Test]
        public void ShouldHandleFundWithMixedValidAndInvalidStocks()
        {
            var jsonWithMixedStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithMixedStocks"",
                        ""stocks"": [""ValidStock"", null, ""AnotherValidStock"", 123, ""LastValidStock""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithMixedStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("FundWithMixedStocks", new HashSet<string>{"ValidStock", "AnotherValidStock", "123", "LastValidStock"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithEmptyStringName()
        {
            var jsonWithEmptyName = @"{
                ""funds"": [
                    {
                        ""name"": """",
                        ""stocks"": [""Stock1""]
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithEmptyName);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithWhitespaceOnlyName()
        {
            var jsonWithWhitespaceName = @"{
                ""funds"": [
                    {
                        ""name"": ""   "",
                        ""stocks"": [""Stock1""]
                    },
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithWhitespaceName);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("ValidFund", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithDuplicateStocks()
        {
            var jsonWithDuplicateStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithDuplicates"",
                        ""stocks"": [""Stock1"", ""Stock2"", ""Stock1"", ""Stock3"", ""Stock2""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithDuplicateStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("FundWithDuplicates", new HashSet<string>{"Stock1", "Stock2", "Stock3"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithStocksContainingWhitespace()
        {
            var jsonWithWhitespaceStocks = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithWhitespaceStocks"",
                        ""stocks"": ["" Stock1 "", ""  Stock2  "", ""Stock3""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithWhitespaceStocks);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("FundWithWhitespaceStocks", new HashSet<string>{"Stock1", "Stock2", "Stock3"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleMalformedJsonStructure()
        {
            var malformedJson = @"{
                ""funds"": [
                    {
                        ""name"": ""ValidFund"",
                        ""stocks"": [""Stock1""]
                    }
                ]
                // Missing closing brace
            ";
            _mockFileWrapper.Setup(x => x.ReadAllText(InvalidJsonPath)).Returns(malformedJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, InvalidJsonPath);

            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void ShouldHandleJsonWithNestedObjects()
        {
            var jsonWithNestedObjects = @"{
                ""funds"": [
                    {
                        ""name"": ""FundWithNested"",
                        ""stocks"": [""Stock1""],
                        ""metadata"": {
                            ""description"": ""Test fund""
                        }
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithNestedObjects);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("FundWithNested", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldVerifyFileWrapperIsCalledWithCorrectPath()
        {
            var validJson = @"{
                ""funds"": [
                    {
                        ""name"": ""TestFund"",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(validJson);

            FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            _mockFileWrapper.Verify(x => x.ReadAllText(ValidJsonPath), Times.Once);
        }

        [Test]
        public void ShouldHandleLargeJsonWithManyFunds()
        {
            var largeJson = @"{
                ""funds"": [
                    {""name"": ""Fund1"", ""stocks"": [""Stock1""]},
                    {""name"": ""Fund2"", ""stocks"": [""Stock2""]},
                    {""name"": ""Fund3"", ""stocks"": [""Stock3""]},
                    {""name"": ""Fund4"", ""stocks"": [""Stock4""]},
                    {""name"": ""Fund5"", ""stocks"": [""Stock5""]}
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(largeJson);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(5, result.Count);
            var mutualFund = new MutualFund("Fund1", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
            mutualFund = new MutualFund("Fund2", new HashSet<string>{"Stock2"});
            Assert.AreEqual(mutualFund, result[1]);
            mutualFund = new MutualFund("Fund3", new HashSet<string>{"Stock3"});
            Assert.AreEqual(mutualFund, result[2]);
            mutualFund = new MutualFund("Fund4", new HashSet<string>{"Stock4"});
            Assert.AreEqual(mutualFund, result[3]);
            mutualFund = new MutualFund("Fund5", new HashSet<string>{"Stock5"});
            Assert.AreEqual(mutualFund, result[4]);
        }

        [Test]
        public void ShouldHandleFundWithSpecialCharactersInName()
        {
            var jsonWithSpecialChars = @"{
                ""funds"": [
                    {
                        ""name"": ""Fund-With_Special.Chars"",
                        ""stocks"": [""Stock1""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithSpecialChars);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("Fund-With_Special.Chars", new HashSet<string>{"Stock1"});
            Assert.AreEqual(mutualFund, result[0]);
        }

        [Test]
        public void ShouldHandleFundWithUnicodeCharactersInStocks()
        {
            var jsonWithUnicode = @"{
                ""funds"": [
                    {
                        ""name"": ""UnicodeFund"",
                        ""stocks"": [""Stock™"", ""Stock®"", ""Stock©""]
                    }
                ]
            }";
            _mockFileWrapper.Setup(x => x.ReadAllText(ValidJsonPath)).Returns(jsonWithUnicode);

            var result = FundsDeserializer.Deserialize(_mockFileWrapper.Object, ValidJsonPath);

            Assert.AreEqual(1, result.Count);
            var mutualFund = new MutualFund("UnicodeFund", new HashSet<string>{"Stock™", "Stock®", "Stock©"});
            Assert.AreEqual(mutualFund, result[0]);
        }
    }
}
