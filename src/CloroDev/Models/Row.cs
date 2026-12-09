using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Row
{
    /// <summary>
    /// Position in the table. A tied position ("T3") gives <c>3</c>. Omitted when Google shows no position.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public double? Rank { get; init; }

    /// <summary>
    /// Team, driver or player
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Team shown under the name of a driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("team")]
    public string? Team { get; init; }

    /// <summary>
    /// Car number of a driver, as written ("#12", "n.1")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// One entry for each column, in the order of <c>columns</c>, as shown ("9", "-12", "7-2-1"). An empty cell is <c>null</c>.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string?> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Labels of Google for the last results, in page order ("W", "Win")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("form")]
    public IReadOnlyList<string>? Form { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Row? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rank.ValueEquals(other.Rank)
            && Name.ValueEquals(other.Name)
            && Team.ValueEquals(other.Team)
            && Number.ValueEquals(other.Number)
            && Values.ValueEquals(other.Values)
            && Form.ValueEquals(other.Form)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rank);
        hash.AddValue(Name);
        hash.AddValue(Team);
        hash.AddValue(Number);
        hash.AddValue(Values);
        hash.AddValue(Form);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
