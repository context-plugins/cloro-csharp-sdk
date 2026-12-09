using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record CitationPill
{
    /// <summary>
    /// 1-based position of this source in the sibling <c>result.sources</c> array.
    /// </summary>
    [JsonPropertyName("position")]
    public required int Position { get; init; }

    /// <summary>
    /// Title of the cited source, the same as its <c>label</c> in <c>result.sources</c>. Can be an empty string.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Direct URL of the cited source.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Host extracted from <c>url</c>, for grouping and display.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 1-based ordinal that all entries from the same chip share. A chip that cites only a Bing search for the prompt has no entries, so its ordinal is not in the array.
    /// </summary>
    [JsonPropertyName("citationPillId")]
    public required int CitationPillId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
