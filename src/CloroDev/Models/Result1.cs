using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Bing search results data
/// </summary>
public record Result1
{
    /// <summary>
    /// Organic results of the first results page, in the shape of the Google Search <c>organicResults</c>
    /// </summary>
    [JsonPropertyName("organicResults")]
    public required IReadOnlyList<OrganicResult> OrganicResults
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ads on the results page, in the shape of the Google Search <c>ads</c>: text ads (<c>type: RESULT</c>) and shopping cards (<c>type: SHOPPING_CARD</c>), in page order. Returned on every request, with no <c>include</c> flag and no extra credits. Omitted when the page has no ads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyList<Ad2>? Ads { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aioverview")]
    public AioverviewVariantBchiij? Aioverview { get; init; }

    /// <summary>
    /// A URL to the full HTML of the results page that Bing rendered. Only when <c>include.html</c> is <c>true</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public IReadOnlyList<string>? Html { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganicResults.ValueEquals(other.OrganicResults)
            && Ads.ValueEquals(other.Ads)
            && Aioverview.ValueEquals(other.Aioverview)
            && Html.ValueEquals(other.Html)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganicResults);
        hash.AddValue(Ads);
        hash.AddValue(Aioverview);
        hash.AddValue(Html);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
