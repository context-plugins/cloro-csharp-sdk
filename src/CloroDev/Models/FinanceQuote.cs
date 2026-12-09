using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// The quote of Google's market summary, on queries for a stock, a fund, an index, a future or a crypto currency (e.g. "aapl stock", "bitcoin price"). Values are text as Google shows them, in the language of the SERP, and the field is omitted from <c>result</c> when the SERP has no market summary.
/// </summary>
public record FinanceQuote
{
    /// <summary>
    /// Name of the instrument as shown (e.g. "Apple Inc", "DAX Performance Index", "Bitcoin")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Ticker symbol (e.g. "AAPL", "DAX", "BTC")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbol")]
    public string? Symbol { get; init; }

    /// <summary>
    /// Exchange of the ticker, as Google Finance names it (e.g. "NASDAQ", "INDEXDB"). Absent on a crypto quote
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchange")]
    public string? Exchange { get; init; }

    /// <summary>
    /// Price as shown (e.g. "348.22", "26.544,21")
    /// </summary>
    [JsonPropertyName("price")]
    public required string Price
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Currency of the price (e.g. "USD", "EUR", "GBX"). Absent on an index
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Change today as shown, with its sign (e.g. "+4.23", "−121,83")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("change")]
    public string? Change { get; init; }

    /// <summary>
    /// Change today in percent as shown, without a sign (e.g. "1.23%", "0,75 %"). The sign is in <c>change</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changePercent")]
    public string? ChangePercent { get; init; }

    /// <summary>
    /// Date and time Google shows under the price. When the market is closed, this is the time of Google's latest after-hours or pre-market quote, so it can be later than the close that <c>price</c> shows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// The key stats under the chart, in page order. The stats depend on the instrument: a stock has its market cap, P/E ratio and dividend, an index its previous close, a future its volume and open interest. On mobile, a stock or a fund has its 52-week high and low as one range (e.g. "243.42 - 355.91"). A crypto quote has no key stats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyStats")]
    public IReadOnlyList<KeyStat>? KeyStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FinanceQuote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Symbol.ValueEquals(other.Symbol)
            && Exchange.ValueEquals(other.Exchange)
            && Price.ValueEquals(other.Price)
            && Currency.ValueEquals(other.Currency)
            && Change.ValueEquals(other.Change)
            && ChangePercent.ValueEquals(other.ChangePercent)
            && Timestamp.ValueEquals(other.Timestamp)
            && KeyStats.ValueEquals(other.KeyStats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Symbol);
        hash.AddValue(Exchange);
        hash.AddValue(Price);
        hash.AddValue(Currency);
        hash.AddValue(Change);
        hash.AddValue(ChangePercent);
        hash.AddValue(Timestamp);
        hash.AddValue(KeyStats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
