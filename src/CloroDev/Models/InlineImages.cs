using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Tiles of Google's Images block, on desktop and mobile: the ones the page shows, then the ones behind "Show more images", with <c>expanded: false</c>. The field is omitted from <c>result</c> when the SERP has no Images block.
/// </summary>
public record InlineImages
{
    /// <summary>
    /// The tiles, in page order
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<Image2>? Images { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineImages? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Images.ValueEquals(other.Images)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Images);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
