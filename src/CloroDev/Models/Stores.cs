using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's Stores block, on desktop and mobile: the merchants that Google shows on shopping queries (e.g. "air fryer") in EU countries. The field is omitted from <c>result</c> when no Stores block appears on the SERP, so clients should treat it as optional.
/// </summary>
public record Stores
{
    /// <summary>
    /// Every merchant of the block, in page order: the ones that the page shows, then the ones behind "Show more", with <c>expanded: false</c>. Text fields are as Google shows them, in the language of the SERP.
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item5> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Stores? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
