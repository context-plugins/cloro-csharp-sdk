using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google's sports block for a league, a team, a player or a tournament, with standings tables, games, a squad or stat leaders. The key is omitted from <c>result</c> when the SERP has no sports block. The block has at least one of <c>standings</c>, <c>games</c>, <c>squad</c> and <c>leaders</c>. A field that is not in a <c>required</c> list is present only when Google shows it.
/// </summary>
public record SportsResults
{
    /// <summary>
    /// Heading of the block: the league, the team or the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Line under the title of a single-competitor block, for example the dates of a tournament or the country of a player
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; init; }

    /// <summary>
    /// Season shown in the season selector of the block
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("season")]
    public string? Season { get; init; }

    /// <summary>
    /// Standings tables. Google serves the visible part of a table: the rows near the top, or near the team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standings")]
    public IReadOnlyList<Standing>? Standings { get; init; }

    /// <summary>
    /// Games and matches. On mobile, a match page (<c>chiefs vs bills</c>) gives only that game and no <c>title</c>, and gives the standings of the two teams in <c>standings</c> when Google shows them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("games")]
    public IReadOnlyList<Game>? Games { get; init; }

    /// <summary>
    /// Squad tab of a team page: one table for each position group. Google serves the selected group only. Each row is a player with <c>name</c>, <c>number</c> (the jersey number as written) and <c>description</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("squad")]
    public IReadOnlyList<Squad>? Squad { get; init; }

    /// <summary>
    /// Stat leaders tab of a league: one table for each stat. Each row has <c>rank</c>, <c>name</c>, <c>team</c> and <c>values</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leaders")]
    public IReadOnlyList<Leader>? Leaders { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SportsResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Subtitle.ValueEquals(other.Subtitle)
            && Season.ValueEquals(other.Season)
            && Standings.ValueEquals(other.Standings)
            && Games.ValueEquals(other.Games)
            && Squad.ValueEquals(other.Squad)
            && Leaders.ValueEquals(other.Leaders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Subtitle);
        hash.AddValue(Season);
        hash.AddValue(Standings);
        hash.AddValue(Games);
        hash.AddValue(Squad);
        hash.AddValue(Leaders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
