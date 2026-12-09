using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record AioverviewWithExpand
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
