using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Core.Validation.Attributes;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record BingMonitorRequest
{
    /// <summary>
    /// The search query. Bing puts the query in the page URL, so the limit is 3,500 characters after URL encoding. A letter, digit or space counts as 1, most punctuation as 3, an accented or Cyrillic letter as 6, and a Chinese, Japanese or Korean character as 9. A longer query returns a 400 error: "Query is too long (max 3,500 characters, fewer for non-Latin scripts)".
    /// </summary>
    [JsonPropertyName("query")]
    [StringLength(3500, MinimumLength = 1)]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    public required CountryCode5 Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of results pages to scrape (1-10). Paid add-on: +2 credits per page after the first (<see href="/guides/providers#provider-list-and-base-costs">pricing</see>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pages")]
    [Minimum(1)]
    [Maximum(10)]
    public int? Pages { get; init; } = 1;

    /// <summary>
    /// The result to start at, as in Bing's own <c>first</c> parameter (1 is the first result). <c>position</c> counts from it. Bing shows no AI summary after its first page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first")]
    [Minimum(1)]
    public int? First { get; init; } = 1;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("include")]
    public IncludeBingMonitorRequest? Include { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
