using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Models.AnyOf;

namespace CloroDev.Models;

public record ChatGptMonitorResponse
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// ChatGPT's response data. An array, with one response for each prompt in order, when <c>prompt</c> is an array.
    /// </summary>
    [JsonPropertyName("result")]
    public required ResultChatGptMonitorResponse Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
