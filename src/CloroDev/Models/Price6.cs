using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Offer price. Omitted when the displayed text can't be parsed.
/// </summary>
public record Price6
{
    /// <summary>
    /// Parsed numeric price. On installment offers, the monthly payment.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    /// <summary>
    /// ISO 4217 code, or the displayed token when it maps to none
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Visible price text verbatim
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("raw")]
    public string? Raw { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
