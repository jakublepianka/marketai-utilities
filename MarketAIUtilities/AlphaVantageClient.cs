using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MarketAIUtilities
{
    public class AlphaVantageClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger;
        private readonly string _apiKey;
        public AlphaVantageClient(
            HttpClient httpClient, 
            ILogger<AlphaVantageClient> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiKey = configuration["AlphaVantage:ApiKey"]
                        ?? throw new InvalidOperationException($"""
                            AlphaVantage API key not configured or environment is not set to 'Development'.
                            Current environment: {configuration["ASPNETCORE_ENVIRONMENT"] ?? "unknown"}.
                        """
                        );
        }

        public async Task<GlobalQuoteResponse?> GetQuoteResponseAsync(
            string symbol,
            CancellationToken cancellationToken = default
            )
        {
            AlphaVantageLog.FetchingQuote(_logger, symbol);

            var response = await _httpClient.GetAsync(
                $"query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                AlphaVantageLog.FailedToFetchQuote(_logger, symbol, (int)response.StatusCode);
                return null;
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<GlobalQuoteResponse>(cancellationToken);
                AlphaVantageLog.QuoteFetched(_logger, symbol);
                return result;
            }
            catch (JsonException ex)
            {
                var raw = await response.Content.ReadAsStringAsync(cancellationToken);
                AlphaVantageLog.FailedToDeserializeQuote(_logger, symbol, raw, ex); 
                return null;
            }
        }

        public async Task<MarketStatusResponse?> GetMarketStatusResponseAsync(
            CancellationToken cancellationToken = default
            )
        {

            AlphaVantageLog.RequestingMarketStatus(_logger);

            var response = await _httpClient.GetAsync(
                $"query?function=MARKET_STATUS&apikey={_apiKey}",
                cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                AlphaVantageLog.FailedToFetchMarketStatus(_logger);
                return null;
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<MarketStatusResponse>(cancellationToken);
                AlphaVantageLog.MarketStatusFetched(_logger);
                return result;
            }
            catch (JsonException ex)
            {
                var raw = await response.Content.ReadAsStringAsync(cancellationToken);
                AlphaVantageLog.FailedToDeserializeMarketStatus(_logger, raw, ex);
                return null;
            }
        }

        public async Task<SymbolSearchResponse?> GetSymbolSearchResponseAsync(
            string keyword,
            CancellationToken cancellationToken = default
            )
        {
            AlphaVantageLog.RequestingSymbolSearch(_logger, keyword);

            var response = await _httpClient.GetAsync(
                 $"query?function=SYMBOL_SEARCH&keywords={keyword}&apikey={_apiKey}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                AlphaVantageLog.FailedToFetchSymbolSearch(_logger, keyword, (int)response.StatusCode);
                return null;
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<SymbolSearchResponse>(cancellationToken);
                AlphaVantageLog.SymbolSearchFetched(_logger, keyword);
                return result;
            }
            catch (JsonException ex)
            {
                var raw = await response.Content.ReadAsStringAsync(cancellationToken);
                AlphaVantageLog.FailedToDeserializeSymbolSearch(_logger, keyword, raw, ex);
                return null;
            }
        }

    }
}
