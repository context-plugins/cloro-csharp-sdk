using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Team
{
    /// <summary>
    /// Team or player name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Score as a string, as shown. A tennis player has <c>sets</c> instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public string? Score { get; init; }

    /// <summary>
    /// Tennis: one entry for each set
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sets")]
    public IReadOnlyList<Set>? Sets { get; init; }

    /// <summary>
    /// Always <c>true</c> when present: the player that Google marks as the winner. Omitted on the other player.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("winner")]
    public bool? Winner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Team? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Score.ValueEquals(other.Score)
            && Sets.ValueEquals(other.Sets)
            && Winner.ValueEquals(other.Winner)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Score);
        hash.AddValue(Sets);
        hash.AddValue(Winner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
