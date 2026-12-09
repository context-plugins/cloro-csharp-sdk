using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record BingAiModeMonitorRequest
{
    /// <summary>
    /// The prompt to send to Bing AI Mode. Bing puts the prompt in the page URL, so the limit is 3,500 characters after URL encoding. A letter, digit or space counts as 1, most punctuation as 3, an accented or Cyrillic letter as 6, and a Chinese, Japanese or Korean character as 9. Thus a CJK prompt can have a maximum of 388 characters. A longer prompt returns a 400 error: "Prompt is too long (max 3,500 characters, fewer for non-Latin scripts)". The prompt cannot contain <c>site:</c> or <c>url:</c> in any letter case, even inside a word such as <c>composite:</c> or <c>Website:</c>, because Bing AI Mode reads them as search operators and does not answer. Such a prompt returns a 400 error: "Prompt cannot contain "site:" or "url:", which Bing AI Mode reads as search operators and does not answer. A space before the colon ("site :") avoids it."
    /// </summary>
    [JsonPropertyName("prompt")]
    [StringLength(3500, MinimumLength = 1)]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    public required CountryCode6 Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateParameter? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("include")]
    public IncludeBingAiModeMonitorRequest? Include { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
