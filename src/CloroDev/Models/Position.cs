using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Position
{
    [JsonPropertyName("x")]
    public required double X { get; init; }

    [JsonPropertyName("y")]
    public required double Y { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
