using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

public record ResultWithProductResults
{
    /// <summary>
    /// One entry: the product panel of the card that issued the token. Same shape as Google Search and AI Mode <c>productResults</c>. Only <c>title</c> is always present.
    /// </summary>
    [JsonPropertyName("productResults")]
    public required IReadOnlyList<ProductResult2> ProductResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResultWithProductResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductResults.ValueEquals(other.ProductResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
