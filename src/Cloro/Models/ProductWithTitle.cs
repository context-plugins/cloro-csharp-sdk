using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

public record ProductWithTitle
{
    /// <summary>
    /// Product name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// 1-indexed rank across all products in all shopping cards in the response (flat, not reset per card).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public int? Position { get; init; }

    /// <summary>
    /// Product page URL with ChatGPT attribution
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// Current price
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public string? Price { get; init; }

    /// <summary>
    /// Product category or style tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("featured_tag")]
    public string? FeaturedTag { get; init; }

    /// <summary>
    /// Merchant information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchant")]
    public string? Merchant { get; init; }

    /// <summary>
    /// Array of product image URLs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image_urls")]
    public IReadOnlyList<string>? ImageUrls { get; init; }

    /// <summary>
    /// Product rating (0-5 scale)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Number of reviews
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("num_reviews")]
    public int? NumReviews { get; init; }

    /// <summary>
    /// Unique product identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Array of shopping offers from different merchants
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offers")]
    public IReadOnlyList<OfferProduct>? Offers { get; init; }

    /// <summary>
    /// Rating source information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating_grouped_citation")]
    public RatingGroupedCitationProduct? RatingGroupedCitation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductWithTitle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Position.ValueEquals(other.Position)
            && Url.ValueEquals(other.Url)
            && Price.ValueEquals(other.Price)
            && FeaturedTag.ValueEquals(other.FeaturedTag)
            && Merchant.ValueEquals(other.Merchant)
            && ImageUrls.ValueEquals(other.ImageUrls)
            && Rating.ValueEquals(other.Rating)
            && NumReviews.ValueEquals(other.NumReviews)
            && Id.ValueEquals(other.Id)
            && Offers.ValueEquals(other.Offers)
            && RatingGroupedCitation.ValueEquals(other.RatingGroupedCitation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Position);
        hash.AddValue(Url);
        hash.AddValue(Price);
        hash.AddValue(FeaturedTag);
        hash.AddValue(Merchant);
        hash.AddValue(ImageUrls);
        hash.AddValue(Rating);
        hash.AddValue(NumReviews);
        hash.AddValue(Id);
        hash.AddValue(Offers);
        hash.AddValue(RatingGroupedCitation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
