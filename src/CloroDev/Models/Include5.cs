using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Models.AnyOf;

namespace CloroDev.Models;

/// <summary>
/// Optional flags for including additional response data
/// </summary>
public record Include5
{
    /// <summary>
    /// Include a URL to the full HTML of the results page that Bing rendered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public bool? Html { get; init; } = false;

    /// <summary>
    /// Include the AI Overview, Bing's AI summary at the top of the results page, as <c>result.aioverview</c>. <c>true</c>, <c>{}</c> and <c>{"markdown": false}</c> return it without <c>markdown</c>. Send <c>{"markdown": true}</c> to also get <c>result.aioverview.markdown</c>. Paid add-on: +2 credits (<see href="/guides/providers#provider-list-and-base-costs">pricing</see>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aioverview")]
    public AioverviewInclude5? Aioverview { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
