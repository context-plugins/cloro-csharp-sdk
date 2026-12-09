using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// The AI Overview, Bing's AI summary at the top of the results page, in the shape of the Google AI Overview. Only when <c>include.aioverview</c> is set. Omitted when Bing shows no AI summary for the query.
/// </summary>
public record Aioverview
{
    /// <summary>
    /// AI Overview text, without the citation chips
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The references of the AI summary in Bing's order, then any other page that a citation chip links
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<Source2> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Inline citation chips in the AI summary. Each entry is one (chip, source) pair: when a chip cites N sources, the array has N entries with the same <c>citationPillId</c>. Group by <c>citationPillId</c> to get the chips. Omitted when the summary has no chips.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citationPills")]
    public IReadOnlyList<CitationPill2>? CitationPills { get; init; }

    /// <summary>
    /// The AI Overview formatted as Markdown, with each chip replaced by links to its sources. Only when <c>include.aioverview.markdown</c> is <c>true</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Aioverview? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Sources.ValueEquals(other.Sources)
            && CitationPills.ValueEquals(other.CitationPills)
            && Markdown.ValueEquals(other.Markdown)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Sources);
        hash.AddValue(CitationPills);
        hash.AddValue(Markdown);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
