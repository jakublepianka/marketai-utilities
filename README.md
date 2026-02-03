# MarketAI Utilities

An intelligent financial market data assistant powered by AI. MarketAI Utilities combines a large language model with real-time financial data APIs to provide conversational access to stock quotes, market status, and symbol search functionality.

## Features

- **AI-Powered Queries**: Ask natural language questions about financial markets
- **Real-Time Stock Data**: Fetch current quotes using Alpha Vantage API
- **Market Status**: Check trading hours and market status by region and type
- **Symbol Search**: Find financial symbols with match scoring and metadata
- **Timezone Support**: Timezone-aware date/time information retrieval
- **Message Persistence**: Store conversation history in SQL Server
- **Observable Architecture**: Distributed tracing and metrics via OpenTelemetry
- **Cloud-Ready**: Built for Azure deployment with service discovery and health checks

## Architecture

This is a .NET 9.0 Aspire-based distributed application with three main components:

### MarketAIUtilities.Console

The main worker service featuring:

- `ServiceWorker`: Hosted service managing chat interactions and AI function invocation
- `AiFunctions`: Static methods providing financial data access tools
- `AlphaVantageClient`: HTTP client for stock market data API
- Entity Framework Core integration with SQL Server

### MarketAIUtilities.ServiceDefaults

Shared service configuration including:

- OpenTelemetry instrumentation (metrics, tracing, logging)
- Service discovery configuration
- HTTP resilience and retry policies
- Health check endpoints

### MarketAIUtilities.AppHost

Aspire host orchestrating:

- SQL Server container with data volume
- Worker service deployment
- Service dependencies and networking

## Prerequisites

- .NET 9.0 SDK
- Docker (for local development)
- Ollama with DeepSeek v3.1:671b-cloud model running on `http://localhost:11434`
- Alpha Vantage API key (free tier available at [alphavantage.co](https://www.alphavantage.co/))
- Azure account (for cloud deployment)

## Usage

Once the application starts, interact with the financial assistant:

```
You: Find Microsoft stock, show its current price and tell me whether its main market is currently open.

AI: [Searches for Microsoft symbol, fetches current quote, checks market status]
    Microsoft (MSFT) is currently trading at $XXX.XX. The US Equity market 
    is open during normal trading hours (9:30 AM - 4:00 PM ET).
```

## Monitoring & Observability

### Azure Dashboard

<img width="955" height="418" alt="Azure-dashboard" src="https://github.com/user-attachments/assets/27defe34-c3f0-49a8-8936-665c71cf9da3" />

<img width="956" height="712" alt="Azure-dashboard2" src="https://github.com/user-attachments/assets/23113a43-7e7f-4d9c-b17d-056fcc6ef490" />


### Service Worker Flow

<img width="1442" height="350" alt="image" src="https://github.com/user-attachments/assets/a368e465-7993-470c-ae8c-b5579025d4d7" />

<img width="1439" height="359" alt="image" src="https://github.com/user-attachments/assets/3d8da98b-d9a2-43d0-9b46-5460ef72e35e" />


The service worker orchestrates:

- User input via Spectre.Console UI
- Chat history management
- AI function invocation via `Microsoft.Extensions.AI`
- Real-time data retrieval from Alpha Vantage
- Message persistence to SQL Server

## API Integration

### Alpha Vantage Functions

- `GLOBAL_QUOTE`: Current stock data
- `MARKET_STATUS`: Trading status by region/type
- `SYMBOL_SEARCH`: Symbol lookup with scoring

## Project Structure

```
marketai-utilities/
├── MarketAIUtilities/
│ ├── AiFunctions.cs # AI tool definitions
│ ├── AlphaVantageClient.cs # API client
│ ├── ServiceWorker.cs # Main hosted service
│ ├── WorkerDbContext.cs # EF Core DbContext
│ └── Program.cs # DI & configuration
├── MarketAIUtilities.AppHost/
│ ├── AppHost.cs # Aspire orchestration
│ └── appsettings.json
├── MarketAIUtilities.ServiceDefaults/
│ └── Extensions.cs # Shared configuration
└── MarketAIUtilities.sln
```


## Dependencies

- `Microsoft.Extensions.AI` – LLM integration framework
- `OllamaSharp` – Ollama API client
- `Aspire` – Distributed application orchestration
- `Entity Framework Core` – ORM with SQL Server provider
- `OpenTelemetry` – Observability instrumentation
- `Spectre.Console` – Rich terminal UI

