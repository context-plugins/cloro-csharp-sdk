using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record BatchTaskFailureResult
{
    /// <summary>
    /// Indicates this task failed.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; } = false;

    /// <summary>
    /// The zero-based position of this task in the original request array.
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    [JsonPropertyName("error")]
    public required Error5 Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
