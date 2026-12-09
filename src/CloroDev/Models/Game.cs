using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Game
{
    /// <summary>
    /// Teams or players, in the order shown
    /// </summary>
    [JsonPropertyName("teams")]
    public required IReadOnlyList<Team> Teams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// State of the game as shown ("Final", "Q2 - 06:18", "Completed")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Day label as shown ("Yesterday")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    /// <summary>
    /// Start time (ISO 8601), on games of the match list
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// Tennis: the draw on a tournament page, or the tournament on a player page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// Tennis: the round ("Round of 32")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("round")]
    public string? Round { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Game? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Teams.ValueEquals(other.Teams)
            && Status.ValueEquals(other.Status)
            && Date.ValueEquals(other.Date)
            && StartTime.ValueEquals(other.StartTime)
            && Group.ValueEquals(other.Group)
            && Round.ValueEquals(other.Round)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Teams);
        hash.AddValue(Status);
        hash.AddValue(Date);
        hash.AddValue(StartTime);
        hash.AddValue(Group);
        hash.AddValue(Round);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
