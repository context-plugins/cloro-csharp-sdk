using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

/// <summary>
/// Bing AI Mode response data
/// </summary>
public record Result
{
    /// <summary>
    /// Bing AI Mode's answer as plain text, without citation chips
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sources for the answer: first the pages Bing read, then any other page that a citation chip links. Empty when the answer has no sources.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<Source> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Inline citation chips in the answer. Each entry is one (chip, source) pair: when a chip cites N sources, the array has N entries with the same <c>citationPillId</c>. Group by <c>citationPillId</c> to get the chips. Empty when the answer has no chips.
    /// </summary>
    [JsonPropertyName("citationPills")]
    public required IReadOnlyList<CitationPill> CitationPills
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Businesses that Bing writes from its own place data for a local prompt, in answer order. Omitted when the answer has no places.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("places")]
    public IReadOnlyList<Place>? Places { get; init; }

    /// <summary>
    /// The sponsored products and text ads that Bing shows above the answer: first the product cards of the carousel, then the text ads. Only when <c>include.ads</c> is <c>true</c>. Omitted when Bing shows no ads for the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyList<Ad>? Ads { get; init; }

    /// <summary>
    /// The answer formatted in Markdown, with citations as links (included when include.markdown is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// A URL to the full HTML of the page that Bing rendered (included when include.html is true).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    [Format(FormatKind.Uri)]
    public string? Html { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Sources.ValueEquals(other.Sources)
            && CitationPills.ValueEquals(other.CitationPills)
            && Places.ValueEquals(other.Places)
            && Ads.ValueEquals(other.Ads)
            && Markdown.ValueEquals(other.Markdown)
            && Html.ValueEquals(other.Html)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Sources);
        hash.AddValue(CitationPills);
        hash.AddValue(Places);
        hash.AddValue(Ads);
        hash.AddValue(Markdown);
        hash.AddValue(Html);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
