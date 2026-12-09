using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Include Google AI Overview in the response. <c>true</c>, <c>{}</c> and <c>{"markdown": false}</c> return the AI Overview without <c>markdown</c>. Send <c>{"markdown": true}</c> to also get <c>result.aioverview.markdown</c>. Paid add-on: one flat +2 credits covers <c>aioverview</c> and <c>paaAioverview</c>, alone or together (<see href="/guides/providers#google-search-multi-page-pricing">pricing</see>).
/// </summary>
public record Aioverview2
{
    /// <summary>
    /// Include AI Overview formatted as markdown in <c>result.aioverview.markdown</c>. Only <c>true</c> turns it on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public bool? Markdown { get; init; } = false;

    /// <summary>
    /// Expand the AI Overview in the <c>include.html</c> page, as if <b>Show more</b> were clicked. Desktop only: on phones, Show more opens AI Mode. <c>result.aioverview</c> holds the full answer with or without the flag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expand")]
    public bool? Expand { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
