using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Standing
{
    /// <summary>
    /// Heading of the table: a division, a group or a conference when the block has several tables, or the selected tab when the block shows one table for each tab (a conference, drivers or constructors, singles)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// Stat columns, in page order. No markup tells which stat a column holds, and the column order changes by sport and league, so the columns keep the labels that Google shows.
    /// </summary>
    [JsonPropertyName("columns")]
    public required IReadOnlyList<Column> Columns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One row for each team, driver or player
    /// </summary>
    [JsonPropertyName("rows")]
    public required IReadOnlyList<Row> Rows
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Standing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Group.ValueEquals(other.Group)
            && Columns.ValueEquals(other.Columns)
            && Rows.ValueEquals(other.Rows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Group);
        hash.AddValue(Columns);
        hash.AddValue(Rows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
