# Bitstamp CSV Parser

A command-line tool that reads the transaction history exported from the Bitstamp interface and calculates statistics about your trades.

## Input file

The input is a transaction history file exported from Bitstamp. The file is in **RFC 4180** CSV format.

How to create the export: _coming soon_.

## Usage

Run the parser with `dotnet run`, passing the path to the CSV file. Run it from the parser project folder:

```sh
cd BitstampCsvParser
dotnet run path/to/transactions.csv
```

Or from any folder, using `--project` to point at the project file:

```sh
dotnet run --project BitstampCsvParser/BitstampCsvParser.csproj path/to/transactions.csv
```

Run the unit tests with `dotnet test`:

```sh
dotnet test
```

## Goals

- Calculate the average price paid for each token, across all buys and sells, grouped by fiat currency (EUR, USD, ...).

## Future phases

- Calculate the profit or loss of the portfolio, using the current price of each token on the exchange.
