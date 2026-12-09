using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's events block: a carousel of event cards (e.g. "events in new york this weekend"), or a list of ticket offers on an artist's queries and in the panel of a venue or a landmark. The field is omitted from <c>result</c> when the SERP has no events block.
/// </summary>
public record Events
{
    /// <summary>
    /// <c>true</c> if the block is open on the page. <c>false</c> when it is in a closed section that the user opens with a tap
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// The events, in page order, including the ones the user sees when scrolling the carousel or under "More". Dates, times and prices are text as shown, in the language of the SERP. A card has a <c>title</c> and a <c>kgmid</c> and no <c>tickets</c>. A tour date has no <c>title</c>. A list row has no <c>description</c>. Fields other than <c>position</c> are present only when Google shows them.
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item3> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Events? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expanded.ValueEquals(other.Expanded)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expanded);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
