using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// EU hotel unit: the booking site of the hotel. Google opens one site. The hotels of the other sites are also returned, with <c>expanded: false</c> on their supplier.
/// </summary>
public record Supplier3
{
    /// <summary>
    /// Booking site
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>true</c> if this booking site is open on the page
    /// </summary>
    [JsonPropertyName("expanded")]
    public required bool Expanded { get; init; }

    /// <summary>
    /// Domain of the booking site
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// The "See more on …" page of the booking site
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
