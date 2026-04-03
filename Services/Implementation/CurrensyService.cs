using BankPaymentAPI.Services.Interfaces;
using HtmlAgilityPack;
using System.Globalization;

namespace BankPaymentAPI.Services.Implementation
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private decimal _cachedRate;
        private DateTime _lastUpdate;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetRate(string from, string to)
        {
            var url = "https://www.nbt.tj/ru/";
            var html = await _httpClient.GetStringAsync(url);

            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);

            var rows = doc.DocumentNode.SelectNodes("//table[contains(@class,'table-borderless')]//tr");
          
            decimal usdToTjs = 0;

            if (rows == null)
            {
                throw new Exception("Table not found");
            }

            foreach (var row in rows)
            {
                var currencyNode = row.SelectSingleNode("./td[1]/strong");
                var valueNode = row.SelectSingleNode("./td[2]");

                if (currencyNode == null || valueNode == null) { 
                    continue; 
                }

                var currency = currencyNode.InnerText.Trim();
                var valueText = valueNode.InnerText
                    .Replace("\n", "")
                    .Replace("\r", "")
                    .Replace("\t", "")
                    .Trim();

                if (!decimal.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out var rate))
                {
                    throw new Exception($"Cannot parse rate: '{valueText}'");
                }

                if (currency == "USD")
                {
                    usdToTjs = rate;
                    break;
                }
            }

            if (usdToTjs == 0)
                throw new Exception("USD rate not found");

            //Логика конвертации
            if (from == "USD" && to == "TJS")
                return usdToTjs;

            if (from == "TJS" && to == "USD")
                return 1 / usdToTjs;

            if (from == "USD" && to == "USD")
                return 1;

            if (from == "TJS" && to == "TJS")
                return 1;

            throw new Exception("Error!");
        }
    }
}
