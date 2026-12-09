using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record MapsSidebar
{
    /// <summary>
    /// Same value as the <c>id</c> of the place in <c>result.map</c>
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Place name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Same value as the <c>position</c> of the place in <c>result.map</c>
    /// </summary>
    [JsonPropertyName("position")]
    public required int Position { get; init; }

    /// <summary>
    /// Intro paragraph of the profile, in Markdown
    /// </summary>
    [JsonPropertyName("summary")]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sections of the profile, in display order. The titles change with the place category.
    /// </summary>
    [JsonPropertyName("sections")]
    public required IReadOnlyList<Section> Sections
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Photos shown in the profile
    /// </summary>
    [JsonPropertyName("photos")]
    public required IReadOnlyList<Photo> Photos
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Google Maps directions link
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directionsUrl")]
    public string? DirectionsUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MapsSidebar? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Position.ValueEquals(other.Position)
            && Summary.ValueEquals(other.Summary)
            && Sections.ValueEquals(other.Sections)
            && Photos.ValueEquals(other.Photos)
            && DirectionsUrl.ValueEquals(other.DirectionsUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Position);
        hash.AddValue(Summary);
        hash.AddValue(Sections);
        hash.AddValue(Photos);
        hash.AddValue(DirectionsUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
