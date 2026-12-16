using System;
using System.Text.Json.Serialization;
using Cloro.Core.Models;

namespace Cloro.Models;

public record BatchTaskFailureResult2
{
    /// <summary>
    /// Indicates this task failed.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("success")]
    public bool Success { get; private init; } = false;

    /// <summary>
    /// The zero-based position of this task in the original request array.
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    [JsonPropertyName("error")]
    public required ErrorBatchTaskFailureResult2 Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
