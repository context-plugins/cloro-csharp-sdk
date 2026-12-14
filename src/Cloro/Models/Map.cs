using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;
using Cloro.Core.Validation;
using Cloro.Core.Validation.Attributes;

namespace Cloro.Models;

public record Map
{
    /// <summary>
    /// Business name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Position in results (1-indexed)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public int? Position { get; init; }

    /// <summary>
    /// Google Place ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placeId")]
    public string? PlaceId { get; init; }

    /// <summary>
    /// Business location
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public Location? Location { get; init; }

    /// <summary>
    /// Contact phone number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Business website URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// Review aggregations from providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public IReadOnlyList<Review>? Reviews { get; init; }

    /// <summary>
    /// Business photos
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("photos")]
    public IReadOnlyList<Photo>? Photos { get; init; }

    /// <summary>
    /// Current open/closed status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openState")]
    public string? OpenState { get; init; }

    /// <summary>
    /// Business category
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Price level (if available)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public JsonElement? Price { get; init; }

    /// <summary>
    /// Map layer grouping label
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layerLabel")]
    public string? LayerLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Map? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Position.ValueEquals(other.Position)
            && PlaceId.ValueEquals(other.PlaceId)
            && Location.ValueEquals(other.Location)
            && PhoneNumber.ValueEquals(other.PhoneNumber)
            && Url.ValueEquals(other.Url)
            && Reviews.ValueEquals(other.Reviews)
            && Photos.ValueEquals(other.Photos)
            && OpenState.ValueEquals(other.OpenState)
            && Category.ValueEquals(other.Category)
            && Price.ValueEquals(other.Price)
            && LayerLabel.ValueEquals(other.LayerLabel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Position);
        hash.AddValue(PlaceId);
        hash.AddValue(Location);
        hash.AddValue(PhoneNumber);
        hash.AddValue(Url);
        hash.AddValue(Reviews);
        hash.AddValue(Photos);
        hash.AddValue(OpenState);
        hash.AddValue(Category);
        hash.AddValue(Price);
        hash.AddValue(LayerLabel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
