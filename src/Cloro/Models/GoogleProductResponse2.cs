using System;
using System.Text.Json.Serialization;
using Cloro.Core.Models;

namespace Cloro.Models;

public record GoogleProductResponse2
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("result")]
    public required ResultWithProductResults Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
