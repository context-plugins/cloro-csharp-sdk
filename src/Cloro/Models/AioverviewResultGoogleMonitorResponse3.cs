using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

/// <summary>
/// Google AI Overview data (if requested). Omitted when Google shows no AI Overview for the query.
/// </summary>
public record AioverviewResultGoogleMonitorResponse3
{
    /// <summary>
    /// Sources referenced in the AI Overview
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<SourceWithRedirectLink>? Sources { get; init; }

    /// <summary>
    /// Inline citation pills extracted from the AI Overview answer. Each entry is one (pill, source) pair: when a pill cites N sources (Google's <c>[Label +N]</c> chips), the array contains N entries sharing the same <c>citationPillId</c> but carrying per-source <c>label</c>, <c>url</c>, and <c>domain</c>. Group by <c>citationPillId</c> to recover the pill-level structure. Omitted from <c>result.aioverview</c> when the answer carries no pills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citationPills")]
    public IReadOnlyList<CitationPillWithRedirectLink>? CitationPills { get; init; }

    /// <summary>
    /// A citation chip's "View related links" flyout items — URLs Google groups under the chip that are NOT in the <c>sources</c> rail (for example a Google Shopping comparison link). Each entry shares the <c>citationPillId</c> of its chip so it can be grouped with that chip's <c>citationPills</c>, but carries no <c>position</c> (a related link is absent from <c>sources</c>). Related links also render inline in <c>markdown</c>, so <c>markdown</c> may contain more URLs than <c>sources</c> / <c>citationPills</c> — the extras are accounted for here. Omitted from <c>result.aioverview</c> when no chip carries related links.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedLinks")]
    public IReadOnlyList<RelatedLinkAioverview>? RelatedLinks { get; init; }

    /// <summary>
    /// AI Overview text content
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// AI Overview content formatted as markdown (if requested)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// Video content included in the AI Overview
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("videos")]
    public IReadOnlyList<VideoAioverview>? Videos { get; init; }

    /// <summary>
    /// Place cards in the AI Overview answer. Omitted when the answer has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("places")]
    public IReadOnlyList<GooglePlace>? Places { get; init; }

    /// <summary>
    /// The place cards that Google geo-tagged, with coordinates. Omitted when the answer has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("map")]
    public IReadOnlyList<GoogleMapPlace>? Map { get; init; }

    /// <summary>
    /// Product cards in the AI Overview answer. Omitted when the answer has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineProducts")]
    public IReadOnlyList<GoogleInlineProduct>? InlineProducts { get; init; }

    /// <summary>
    /// Sponsored ads injected by Google inside the AI Overview
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyList<AdsAioverview>? Ads { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AioverviewResultGoogleMonitorResponse3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sources.ValueEquals(other.Sources)
            && CitationPills.ValueEquals(other.CitationPills)
            && RelatedLinks.ValueEquals(other.RelatedLinks)
            && Text.ValueEquals(other.Text)
            && Markdown.ValueEquals(other.Markdown)
            && Videos.ValueEquals(other.Videos)
            && Places.ValueEquals(other.Places)
            && Map.ValueEquals(other.Map)
            && InlineProducts.ValueEquals(other.InlineProducts)
            && Ads.ValueEquals(other.Ads)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sources);
        hash.AddValue(CitationPills);
        hash.AddValue(RelatedLinks);
        hash.AddValue(Text);
        hash.AddValue(Markdown);
        hash.AddValue(Videos);
        hash.AddValue(Places);
        hash.AddValue(Map);
        hash.AddValue(InlineProducts);
        hash.AddValue(Ads);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
