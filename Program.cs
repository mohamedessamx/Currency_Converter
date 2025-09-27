using System;
using System.Globalization;
using System.Collections.Generic;

namespace CurrencyConverterConsole;

class Program
{
    static readonly Dictionary<string, decimal> UsdRates = new(StringComparer.OrdinalIgnoreCase)
    {
        // Base: 1 USD -> X target currency (demo rates, update anytime)
        ["USD"] = 1.00m,
        ["EUR"] = 0.92m,
        ["EGP"] = 50.00m
    };

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "CurrencyConverterConsole (.NET 8)";
        Console.Clear();
        Console.WriteLine("=== CurrencyConverterConsole (.NET 8) ===");
        Console.WriteLine("Available currencies: USD, EUR, EGP");
        Console.WriteLine("Type 'exit' at any prompt to quit.");
        Console.WriteLine();

        while (true)
        {
            Console.Write($"From currency ({string.Join('/', UsdRates.Keys)}): ");
            var from = Console.ReadLine();
            if (IsExit(from)) break;

            Console.Write($"To currency ({string.Join('/', UsdRates.Keys)}): ");
            var to = Console.ReadLine();
            if (IsExit(to)) break;

            Console.Write("Amount: ");
            var amountStr = Console.ReadLine();
            if (IsExit(amountStr)) break;

            try
            {
                if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                    throw new Exception("Currency codes are required.");

                var amount = ParseDecimal(amountStr!);
                var result = ConvertCurrency(from!, to!, amount);
                Console.WriteLine($"{amount} {from!.ToUpper()} = {result} {to!.ToUpper()}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }
        }
    }

    static bool IsExit(string? s) => string.Equals(s?.Trim(), "exit", StringComparison.OrdinalIgnoreCase);

    static decimal ConvertCurrency(string from, string to, decimal amount)
    {
        if (!UsdRates.ContainsKey(from)) throw new Exception($"Unsupported currency: {from}");
        if (!UsdRates.ContainsKey(to))   throw new Exception($"Unsupported currency: {to}");

        // Convert 'from' -> USD -> 'to'
        decimal amountInUsd = amount / UsdRates[from]; // because UsdRates are "1 USD -> X target"
        decimal amountInTo  = amountInUsd * UsdRates[to];

        return Math.Round(amountInTo, 2, MidpointRounding.AwayFromZero);
    }

    static decimal ParseDecimal(string s)
    {
        if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
            return v;
        throw new Exception($"Not a valid number: {s}");
    }
}
