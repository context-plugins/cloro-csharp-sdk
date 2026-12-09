using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

/// <summary>
/// Meta AI response data
/// </summary>
public record Result2
{
    /// <summary>
    /// Meta AI's answer as plain text, without citation chips
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The web pages that Meta AI found for the answer, one entry per URL, in Meta's order. Empty when the answer has no sources.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<Source3> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Inline citation chips in the answer. Each entry is one (chip, source) pair: when a chip cites N sources, the array has N entries with the same <c>citationPillId</c>. Group by <c>citationPillId</c> to get the chips. Empty when the answer has no chips.
    /// </summary>
    [JsonPropertyName("citationPills")]
    public required IReadOnlyList<CitationPill3> CitationPills
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The answer formatted in Markdown, as Meta AI writes it, without citation chips (included when include.markdown is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// A URL to the page that Meta AI drew for the answer (included when include.html is true).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    [Format(FormatKind.Uri)]
    public string? Html { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Sources.ValueEquals(other.Sources)
            && CitationPills.ValueEquals(other.CitationPills)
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
        hash.AddValue(Markdown);
        hash.AddValue(Html);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
