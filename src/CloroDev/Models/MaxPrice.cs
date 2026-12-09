using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// High end of a fare range ("₹728 - ₹4,331")
/// </summary>
public record MaxPrice
{
    /// <summary>
    /// Numeric fare
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    /// <summary>
    /// Currency symbol (<c>£</c>, <c>€</c>, <c>₹</c>)
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fare text as shown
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
