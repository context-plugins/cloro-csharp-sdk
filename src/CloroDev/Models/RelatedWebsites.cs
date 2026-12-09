using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's carousel of site cards: "Related websites", "Find results on", a list of pages on other sites under a heading of its own ("Job sites", "Place sites"), or the websites of the places next to the EU places unit. The field is omitted from <c>result</c> when the SERP has no such carousel.
/// </summary>
public record RelatedWebsites
{
    /// <summary>
    /// Label of the carousel as shown, in the language of the SERP. Present only when Google shows one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("heading")]
    public string? Heading { get; init; }

    /// <summary>
    /// Site cards, in the order shown
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RelatedWebsites? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Heading.ValueEquals(other.Heading)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Heading);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
