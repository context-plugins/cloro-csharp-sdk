using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

/// <summary>
/// Google News results data
/// </summary>
public record ResultGoogleNewsMonitorResponse2
{
    /// <summary>
    /// News articles from Google News
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newsResults")]
    public IReadOnlyList<NewsResultResult>? NewsResults { get; init; }

    /// <summary>
    /// Raw HTML from Google News pages (if requested)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public IReadOnlyList<string>? Html { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResultGoogleNewsMonitorResponse2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NewsResults.ValueEquals(other.NewsResults)
            && Html.ValueEquals(other.Html)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NewsResults);
        hash.AddValue(Html);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
