using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Visual showcase metadata attached to a shopping product (image, background, and per-slot placement).
/// </summary>
public record ShowcaseMetadata
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public ImageShowcaseMetadata? Image { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("background")]
    public Background? Background { get; init; }

    /// <summary>
    /// Slot map keyed by slot identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slots")]
    public IReadOnlyDictionary<string, ShowcaseSlot>? Slots
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Free-form debug metadata; opaque to clients
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("debug")]
    public IReadOnlyDictionary<string, JsonElement>? Debug
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShowcaseMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Image.ValueEquals(other.Image)
            && Background.ValueEquals(other.Background)
            && Slots.ValueEquals(other.Slots)
            && Debug.ValueEquals(other.Debug)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Image);
        hash.AddValue(Background);
        hash.AddValue(Slots);
        hash.AddValue(Debug);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
