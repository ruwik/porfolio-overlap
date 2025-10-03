using System;
using System.Collections.Generic;
using GeekTrust.Model;
using GeekTrust.Wrapper;
using Newtonsoft.Json.Linq;

namespace GeekTrust.Deserlization
{
    public static class FundsDeserializer
    {
        private static MutualFund ParseFund(JToken unparsedFund)
        {
            var name = unparsedFund["name"].ToString().Trim();
            if (string.IsNullOrEmpty(name)) return null;
            var stocks = new HashSet<string>();
            foreach (var stock in unparsedFund["stocks"])
            {
                var parsedStock = stock.ToString().Trim();
                if (string.IsNullOrEmpty(parsedStock)) continue;
                stocks.Add(parsedStock);
            }
            return new MutualFund(name, stocks);
        }

        public static List<MutualFund> Deserialize(IFileWrapper fileWrapper, string path)
        {
            try
            {
                var funds = new List<MutualFund>();
                var fileContent = fileWrapper.ReadAllText(path);
                if (string.IsNullOrEmpty(fileContent)) return funds;

                var parsedFunds = JObject.Parse(fileContent);
                var fundsFromFile = parsedFunds["funds"];

                if (fundsFromFile == null || fundsFromFile.Type == JTokenType.Null) return funds;

                foreach (var unParsedFund in (JArray)fundsFromFile)
                {
                    try
                    {
                        var fund = ParseFund(unParsedFund);
                        if (fund == null) continue;
                        funds.Add(fund);
                    }
                    catch (Exception e)
                    {
                        // ignored
                    }
                }

                return funds;
            }
            catch (Exception e)
            {
                return new List<MutualFund>();
            }
        }
    }
}