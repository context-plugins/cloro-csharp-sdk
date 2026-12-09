using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's comparison shopping sites block, on desktop and mobile. In the EEA, Google shows it on product queries (e.g. "fiets kopen") under the EU Digital Markets Act: a list of comparison shopping sites, each with a carousel of products. The field is omitted from <c>result</c> when no such block appears on the SERP, so clients should treat it as optional.
/// </summary>
public record ComparisonShoppingSites
{
    /// <summary>
    /// Heading of the block as shown (e.g. "Vergelijkingssites", "Comparison sites"), sometimes a category (e.g. "Air Fryers"). Absent when Google shows none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The products of every site in one list, in page order. The page opens the first site only: the products of the other sites, and of the sites behind "More products", have <c>expanded: false</c>. Values are text as Google shows them, in the language of the SERP.
    /// </summary>
    [JsonPropertyName("products")]
    public required IReadOnlyList<Product1> Products
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComparisonShoppingSites? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Products.ValueEquals(other.Products)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Products);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
