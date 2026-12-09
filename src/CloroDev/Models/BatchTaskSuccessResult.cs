using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record BatchTaskSuccessResult
{
    /// <summary>
    /// Indicates this task was created successfully.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    /// <summary>
    /// The zero-based position of this task in the original request array.
    /// </summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    [JsonPropertyName("task")]
    public required TaskModel Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("credits")]
    public required Credits Credits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
