using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's "Top sights" block, on desktop and mobile: the sights to visit that Google shows on travel queries about a city or a place (e.g. "things to do in rome", "cliffs of moher"), also shown as "Things to do" or "Things to do nearby". The field is omitted from <c>result</c> when no such block appears on the SERP, so clients should treat it as optional.
/// </summary>
public record TopSights
{
    /// <summary>
    /// Heading of the block as shown (e.g. "Top sights in Rome", "Things to do nearby"). Present only when the block shows a heading.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The sights, in page order, including the ones behind the carousel's arrow. These sights are not in <c>localResults</c>. Values are text as Google shows them, in the language of the SERP.
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item6> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The "More things to do" link: Google's search for more things to do (absolute URL). Present only when the block shows the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("moreLink")]
    public string? MoreLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopSights? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Items.ValueEquals(other.Items)
            && MoreLink.ValueEquals(other.MoreLink)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Items);
        hash.AddValue(MoreLink);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
