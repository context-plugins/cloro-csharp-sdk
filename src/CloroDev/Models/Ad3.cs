using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record Ad3
{
    /// <summary>
    /// Position within the ad block (1-indexed)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public double? Position { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockPosition")]
    public BlockPosition1? BlockPosition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type5? Type { get; init; }

    /// <summary>
    /// Ad title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Destination URL of the ad. For <c>type: SHOPPING_CARD</c> items this is a Google <c>aclk?</c>-redirected URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// Page number where the ad was found
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public double? Page { get; init; }

    /// <summary>
    /// Formatted URL as displayed in the ad
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayedUrl")]
    public string? DisplayedUrl { get; init; }

    /// <summary>
    /// Domain name of the advertiser
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// Ad description text. For <c>type: RESULT</c> items this is classic ad copy. For <c>type: SHOPPING_CARD</c> items it carries category-specific subtitle fragments joined with <c>·</c> (e.g. vehicle condition + city: <c>Used - 94k miles · Greeley</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Carousel header label for shopping-card ads. Examples observed today include <c>Sponsored products</c>, <c>Sponsored vehicles</c>, and <c>Sponsored hotels</c>. Omitted for <c>type: RESULT</c> text ads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceVariantGrxbxy? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oldPrice")]
    public OldPriceVariantZdfija? OldPrice { get; init; }

    /// <summary>
    /// Merchant/dealer name attached to a <c>type: SHOPPING_CARD</c> ad. For a hotel card inside a text ad, this is the advertiser of that text ad (e.g. <c>Booking.com</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("store")]
    public string? Store { get; init; }

    /// <summary>
    /// Average star rating (0–5) on hotel and travel <c>type: SHOPPING_CARD</c> ads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Review count as displayed by Google (e.g. "3.3k"). Free-form string — not normalized to a number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public string? Reviews { get; init; }

    /// <summary>
    /// Hero image URL served by Google's <c>encrypted-tbn</c> CDN for <c>type: SHOPPING_CARD</c> ads. Omitted when the lazy-image chain cannot resolve a non-placeholder source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    [Format(FormatKind.Uri)]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Sitelinks displayed under the ad
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sitelinks")]
    public IReadOnlyList<Sitelinks1>? Sitelinks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ad3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && BlockPosition.ValueEquals(other.BlockPosition)
            && Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Url.ValueEquals(other.Url)
            && Page.ValueEquals(other.Page)
            && DisplayedUrl.ValueEquals(other.DisplayedUrl)
            && Domain.ValueEquals(other.Domain)
            && Description.ValueEquals(other.Description)
            && Category.ValueEquals(other.Category)
            && Price.ValueEquals(other.Price)
            && OldPrice.ValueEquals(other.OldPrice)
            && Store.ValueEquals(other.Store)
            && Rating.ValueEquals(other.Rating)
            && Reviews.ValueEquals(other.Reviews)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Sitelinks.ValueEquals(other.Sitelinks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(BlockPosition);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Url);
        hash.AddValue(Page);
        hash.AddValue(DisplayedUrl);
        hash.AddValue(Domain);
        hash.AddValue(Description);
        hash.AddValue(Category);
        hash.AddValue(Price);
        hash.AddValue(OldPrice);
        hash.AddValue(Store);
        hash.AddValue(Rating);
        hash.AddValue(Reviews);
        hash.AddValue(ImageUrl);
        hash.AddValue(Sitelinks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
