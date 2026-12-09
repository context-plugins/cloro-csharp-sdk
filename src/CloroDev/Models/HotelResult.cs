using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record HotelResult
{
    /// <summary>
    /// Heading of the block, when shown. On mobile, a More hotels carousel has no title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The hotels, in page order. Empty in Hotels in popular areas, where the hotels are in <c>areas</c>.
    /// </summary>
    [JsonPropertyName("hotels")]
    public required IReadOnlyList<Hotel> Hotels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hotels in popular areas (mobile, United States): the areas. Google opens the first area. The hotels of the other areas are also returned, with <c>expanded: false</c> on their area.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("areas")]
    public IReadOnlyList<Area>? Areas { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HotelResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Hotels.ValueEquals(other.Hotels)
            && Areas.ValueEquals(other.Areas)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Hotels);
        hash.AddValue(Areas);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
