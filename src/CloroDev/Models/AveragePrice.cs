using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Average price in the area
/// </summary>
public record AveragePrice
{
    /// <summary>
    /// Numeric price. Omitted when the number does not parse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public double? Value { get; init; }

    /// <summary>
    /// Currency symbol (<c>$</c>, <c>€</c>, <c>kr</c>). Omitted when the text has no currency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Price text as shown
    /// </summary>
    [JsonPropertyName("raw")]
    public required string Raw
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
