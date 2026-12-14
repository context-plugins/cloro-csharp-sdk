using System;
using System.Text.Json.Serialization;
using Cloro.Core.Models;

namespace Cloro.Models;

public record AiModeMonitorResponse3
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// AI Mode response data
    /// </summary>
    [JsonPropertyName("result")]
    public required ResultAiModeMonitorResponse3 Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
