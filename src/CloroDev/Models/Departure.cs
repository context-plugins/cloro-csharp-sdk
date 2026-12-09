using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Departure
{
    /// <summary>
    /// Position in page order (1-indexed), across the booking sites of the EU route unit
    /// </summary>
    [JsonPropertyName("position")]
    public required double Position { get; init; }

    /// <summary>
    /// Departure time as shown ("06:29", "5:10 am")
    /// </summary>
    [JsonPropertyName("departureTime")]
    public required string DepartureTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Arrival time as shown
    /// </summary>
    [JsonPropertyName("arrivalTime")]
    public required string ArrivalTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of days after the departure day, when the trip arrives on a later day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arrivalDayOffset")]
    public double? ArrivalDayOffset { get; init; }

    /// <summary>
    /// Duration as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    /// <summary>
    /// Changes as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changes")]
    public string? Changes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceWithRequiredValue? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPrice")]
    public MaxPriceDeparture? MaxPrice { get; init; }

    /// <summary>
    /// Company or train as shown, or "Multiple trains"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operator")]
    public string? Operator { get; init; }

    /// <summary>
    /// <c>true</c> if the page shows the departure without a click
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supplier")]
    public SupplierDeparture? Supplier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
