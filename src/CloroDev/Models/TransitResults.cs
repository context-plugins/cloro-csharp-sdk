using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's train and bus block (one block for both, and the result does not tell which), shown on route queries ("train tickets london to manchester") and on some flight queries ("Consider taking the train"). The key is omitted from <c>result</c> when the SERP has no transit block.
/// </summary>
public record TransitResults
{
    /// <summary>
    /// Heading of the block
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Origin in the route form: a station or a city
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public string? Origin { get; init; }

    /// <summary>
    /// Destination in the route form
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// Date of the departures as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    /// <summary>
    /// Duration of the fastest trip as shown. On the EU route unit, this value is in each <c>supplier</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fastest")]
    public string? Fastest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cheapest")]
    public CheapestVariantAnbtyq? Cheapest { get; init; }

    /// <summary>
    /// Number of departures in one day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dailyDepartures")]
    public double? DailyDepartures { get; init; }

    /// <summary>
    /// All the departures on the page, in page order. This includes the departures that the page shows only after a click ("N earlier trains", "More options", a closed booking site), with <c>expanded: false</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("departures")]
    public IReadOnlyList<Departure>? Departures { get; init; }

    /// <summary>
    /// EU route unit: the transport websites next to the unit, one for each operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("websites")]
    public IReadOnlyList<Website>? Websites { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Origin.ValueEquals(other.Origin)
            && Destination.ValueEquals(other.Destination)
            && Date.ValueEquals(other.Date)
            && Fastest.ValueEquals(other.Fastest)
            && Cheapest.ValueEquals(other.Cheapest)
            && DailyDepartures.ValueEquals(other.DailyDepartures)
            && Departures.ValueEquals(other.Departures)
            && Websites.ValueEquals(other.Websites)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Origin);
        hash.AddValue(Destination);
        hash.AddValue(Date);
        hash.AddValue(Fastest);
        hash.AddValue(Cheapest);
        hash.AddValue(DailyDepartures);
        hash.AddValue(Departures);
        hash.AddValue(Websites);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
