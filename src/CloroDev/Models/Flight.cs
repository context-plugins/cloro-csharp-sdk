using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Flight
{
    /// <summary>
    /// Heading of the block
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// <c>true</c> if the block is open on the page. <c>false</c> when it is a closed section that the user opens with a tap.
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// Origin of the search as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public string? Origin { get; init; }

    /// <summary>
    /// Destination of the search as shown. A widget that lists destinations has no <c>destination</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// Dates of the search of an EU block, as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dates")]
    public string? Dates { get; init; }

    /// <summary>
    /// Departure date in the form of the widget
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("departureDate")]
    public string? DepartureDate { get; init; }

    /// <summary>
    /// Return date in the form of the widget. Absent for a one-way search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnDate")]
    public string? ReturnDate { get; init; }

    /// <summary>
    /// Cabin class as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cabin")]
    public string? Cabin { get; init; }

    /// <summary>
    /// Trip type as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tripType")]
    public string? TripType { get; init; }

    /// <summary>
    /// Passengers as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("passengers")]
    public string? Passengers { get; init; }

    /// <summary>
    /// The rows, in page order, also the rows under "More". A row has only the fields that Google shows for it: <c>airline</c> on airline rows, <c>destination</c> on destination rows, <c>origin</c> on origins rows, <c>supplier</c> on route block rows.
    /// </summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<Option1> Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Flight? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Expanded.ValueEquals(other.Expanded)
            && Origin.ValueEquals(other.Origin)
            && Destination.ValueEquals(other.Destination)
            && Dates.ValueEquals(other.Dates)
            && DepartureDate.ValueEquals(other.DepartureDate)
            && ReturnDate.ValueEquals(other.ReturnDate)
            && Cabin.ValueEquals(other.Cabin)
            && TripType.ValueEquals(other.TripType)
            && Passengers.ValueEquals(other.Passengers)
            && Options.ValueEquals(other.Options)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Expanded);
        hash.AddValue(Origin);
        hash.AddValue(Destination);
        hash.AddValue(Dates);
        hash.AddValue(DepartureDate);
        hash.AddValue(ReturnDate);
        hash.AddValue(Cabin);
        hash.AddValue(TripType);
        hash.AddValue(Passengers);
        hash.AddValue(Options);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
