using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// EU route unit: the booking site of the departure, with its own summary. The fastest trip and the cheapest fare are different on each site.
/// </summary>
public record Supplier1
{
    /// <summary>
    /// Booking site
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>true</c> if this booking site is open on the page
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// Domain of the booking site
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// The "See more on …" page of the booking site
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>
    /// Duration of the fastest trip on this site as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fastest")]
    public string? Fastest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cheapest")]
    public CheapestVariantAnbtyq? Cheapest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
