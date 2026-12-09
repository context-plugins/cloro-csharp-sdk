using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Place
{
    /// <summary>
    /// 0-based position of the place in this array
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    /// <summary>
    /// Name of the place in its Bing listing. When Bing cites no listing, the heading of the place in the answer.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Bing listing ID. Omitted when Bing cites no listing for the place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placeId")]
    public string? PlaceId { get; init; }

    /// <summary>
    /// URL of the Bing listing. Omitted when Bing cites no listing for the place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>
    /// Phone number, from the phone link or from a line that holds only a phone number. Omitted when the answer gives none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// Each line of the place that starts with a bold label and a colon, as Bing wrote it, in answer order. The labels follow the answer's language, so read the address and hours here. Empty when Bing writes the place with no labeled lines.
    /// </summary>
    [JsonPropertyName("details")]
    public required IReadOnlyList<Detail> Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Place? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Index.ValueEquals(other.Index)
            && Title.ValueEquals(other.Title)
            && PlaceId.ValueEquals(other.PlaceId)
            && Link.ValueEquals(other.Link)
            && Phone.ValueEquals(other.Phone)
            && Details.ValueEquals(other.Details)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Index);
        hash.AddValue(Title);
        hash.AddValue(PlaceId);
        hash.AddValue(Link);
        hash.AddValue(Phone);
        hash.AddValue(Details);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
