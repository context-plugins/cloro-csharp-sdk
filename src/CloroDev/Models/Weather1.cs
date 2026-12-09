using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's weather card, on weather queries (e.g. "weather new york") and in the header of some places. Each field is present only when the card shows it, and the field is omitted from <c>result</c> when the SERP has no weather card.
/// </summary>
public record Weather1
{
    /// <summary>
    /// The place the forecast is for, as shown, in the language of the SERP
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Temperature unit (<c>°C</c> or <c>°F</c>). Absent when the card does not show it, as on most mobile cards
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current")]
    public Daily? Current { get; init; }

    /// <summary>
    /// The hourly forecast, in order. On desktop, each hour names its day ("Wednesday 9:00 AM") and the list covers the days of the forecast. On mobile and in the AI Overview, the list is the next 24 hours, starting now ("Now", "2 AM"), and the day changes after midnight without a label.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hourly")]
    public IReadOnlyList<Hourly>? Hourly { get; init; }

    /// <summary>
    /// The daily forecast, in order, starting today. A day shows its weekday ("Thu"), not a date. Over 10 days a weekday can appear two times, so read the list by position: the first item is today.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily")]
    public IReadOnlyList<Daily>? Daily { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Weather1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Location.ValueEquals(other.Location)
            && Unit.ValueEquals(other.Unit)
            && Current.ValueEquals(other.Current)
            && Hourly.ValueEquals(other.Hourly)
            && Daily.ValueEquals(other.Daily)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Location);
        hash.AddValue(Unit);
        hash.AddValue(Current);
        hash.AddValue(Hourly);
        hash.AddValue(Daily);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
