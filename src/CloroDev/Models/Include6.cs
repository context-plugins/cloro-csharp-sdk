using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Optional flags for including additional response formats
/// </summary>
public record Include6
{
    /// <summary>
    /// Include a URL to the full HTML of the page that Bing rendered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public bool? Html { get; init; } = false;

    /// <summary>
    /// Include the answer formatted in Markdown in the result. <c>result.markdown</c> is returned only when this is <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public bool? Markdown { get; init; } = false;

    /// <summary>
    /// Include the sponsored products and text ads that Bing shows above the answer in <c>result.ads</c>. Paid add-on: +1 credit, also when Bing shows no ads (<see href="/guides/providers#provider-list-and-base-costs">pricing</see>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public bool? Ads { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
