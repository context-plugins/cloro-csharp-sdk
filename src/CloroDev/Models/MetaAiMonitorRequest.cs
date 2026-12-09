using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record MetaAiMonitorRequest
{
    /// <summary>
    /// The prompt to send to Meta AI, up to 10,000 characters.
    /// </summary>
    [JsonPropertyName("prompt")]
    [StringLength(10000, MinimumLength = 1)]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    public required CountryCode7 Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateParameter? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("include")]
    public IncludeMetaAiMonitorRequest? Include { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
