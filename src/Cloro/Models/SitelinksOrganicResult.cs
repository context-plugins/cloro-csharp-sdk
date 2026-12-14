using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

/// <summary>
/// Sitelinks displayed under the main result
/// </summary>
public record SitelinksOrganicResult
{
    /// <summary>
    /// Inline sitelinks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inline")]
    public IReadOnlyList<InlineSitelinks>? Inline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SitelinksOrganicResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Inline.ValueEquals(other.Inline)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Inline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
