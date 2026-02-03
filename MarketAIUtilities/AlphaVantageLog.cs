using Microsoft.Extensions.Logging;

namespace MarketAIUtilities
{
    public static partial class AlphaVantageLog
    {
        [LoggerMessage(LogLevel.Information, "Fetching quote for symbol: {Symbol}")]
        public static partial void FetchingQuote(this ILogger logger, string symbol);

        [LoggerMessage(LogLevel.Warning, "Failed to fetch quote for {Symbol}. StatusCode: {StatusCode}")]
        public static partial void FailedToFetchQuote(this ILogger logger, string symbol, int statusCode);

        [LoggerMessage(LogLevel.Information, "Successfully fetched and deserialized quote for {Symbol}")]
        public static partial void QuoteFetched(this ILogger logger, string symbol);

        [LoggerMessage(LogLevel.Error, "Failed to deserialize quote for {Symbol}. Raw response: {RawContent}")]
        public static partial void FailedToDeserializeQuote(this ILogger logger, string symbol, string rawContent, Exception exception);

        [LoggerMessage(LogLevel.Information, "Requesting market status information")]
        public static partial void RequestingMarketStatus(this ILogger logger);

        [LoggerMessage(LogLevel.Error, "Failed to fetch market status")]
        public static partial void FailedToFetchMarketStatus(this ILogger logger);

        [LoggerMessage(LogLevel.Information, "Successfully fetched and deserialized market status")]
        public static partial void MarketStatusFetched(this ILogger logger);

        [LoggerMessage(LogLevel.Error, "Failed to deserialize market status. Raw response: {RawContent}")]
        public static partial void FailedToDeserializeMarketStatus(this ILogger logger, string rawContent, Exception exception);

        [LoggerMessage(LogLevel.Information, "Requesting symbol search information for {Keyword}")]
        public static partial void RequestingSymbolSearch(this ILogger logger, string keyword);

        [LoggerMessage(LogLevel.Error, "Failed to fetch symbol search results for {Keyword}. StatusCode: {StatusCode}")]
        public static partial void FailedToFetchSymbolSearch(this ILogger logger, string keyword, int statusCode);

        [LoggerMessage(LogLevel.Information, "Successfully fetched and deserialized symbol search results for {Keyword}")]
        public static partial void SymbolSearchFetched(this ILogger logger, string keyword);

        [LoggerMessage(LogLevel.Error, "Failed to deserialize symbol search results for {Keyword}. Raw response: {RawContent}")]
        public static partial void FailedToDeserializeSymbolSearch(this ILogger logger, string keyword, string rawContent, Exception exception);
    }
}
