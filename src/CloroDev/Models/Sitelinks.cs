using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Sitelinks displayed under the main result. Present only when Google shows them.
/// </summary>
public record Sitelinks
{
    /// <summary>
    /// A row of links under the result, or link cards on mobile
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inline")]
    public IReadOnlyList<Inline>? Inline { get; init; }

    /// <summary>
    /// Larger links under the result, each with a snippet. Desktop only
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expanded")]
    public IReadOnlyList<Expanded>? Expanded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sitelinks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Inline.ValueEquals(other.Inline)
            && Expanded.ValueEquals(other.Expanded)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Inline);
        hash.AddValue(Expanded);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
