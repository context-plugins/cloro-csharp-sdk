using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Area
{
    /// <summary>
    /// Area
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("averagePrice")]
    public AveragePriceArea? AveragePrice { get; init; }

    /// <summary>
    /// Line beside the average price ("Neighborhood", "Park and garden")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// <c>true</c> if the area is open on the page
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// The hotels of the area, with the same fields as the hotels of the block
    /// </summary>
    [JsonPropertyName("hotels")]
    public required IReadOnlyList<Hotel> Hotels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Area? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AveragePrice.ValueEquals(other.AveragePrice)
            && Description.ValueEquals(other.Description)
            && Expanded.ValueEquals(other.Expanded)
            && Hotels.ValueEquals(other.Hotels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AveragePrice);
        hash.AddValue(Description);
        hash.AddValue(Expanded);
        hash.AddValue(Hotels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
