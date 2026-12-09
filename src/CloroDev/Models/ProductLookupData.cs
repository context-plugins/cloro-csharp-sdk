using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Structured product lookup query data
/// </summary>
public record ProductLookupData
{
    /// <summary>
    /// Search query used for this product
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_query")]
    public string? RequestQuery { get; init; }

    /// <summary>
    /// Provider-to-ID mapping
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all_ids")]
    public IReadOnlyDictionary<string, JsonElement>? AllIds
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata_sources")]
    public IReadOnlyList<string>? MetadataSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductLookupData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequestQuery.ValueEquals(other.RequestQuery)
            && AllIds.ValueEquals(other.AllIds)
            && MetadataSources.ValueEquals(other.MetadataSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequestQuery);
        hash.AddValue(AllIds);
        hash.AddValue(MetadataSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
