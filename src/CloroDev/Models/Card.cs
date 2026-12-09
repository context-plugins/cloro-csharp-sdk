using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

public record Card
{
    /// <summary>
    /// Card title
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Card description text
    /// </summary>
    [JsonPropertyName("body")]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Card destination URL
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Card image URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    [Format(FormatKind.Uri)]
    public string? Image { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
