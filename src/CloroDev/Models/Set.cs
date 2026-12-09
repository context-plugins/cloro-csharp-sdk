using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Set
{
    /// <summary>
    /// Games in the set, as shown
    /// </summary>
    [JsonPropertyName("games")]
    public required string Games
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Points of the player in the tiebreak, as a string. Present only after a tiebreak.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tiebreak")]
    public string? Tiebreak { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
