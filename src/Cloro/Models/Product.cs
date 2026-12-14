using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

public record Product
{
    /// <summary>
    /// Product identifier information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product")]
    public ProductWithId? ProductValue { get; init; }

    /// <summary>
    /// 1-indexed rank across all products in all shopping cards in the response (flat, not reset per card).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public int? Position { get; init; }

    /// <summary>
    /// Unique offer identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offerId")]
    public string? OfferId { get; init; }

    /// <summary>
    /// Product page URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// Product name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Product description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Product images with titles and URLs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<Image>? Images { get; init; }

    /// <summary>
    /// Product specifications (e.g., Color, Size)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("specifications")]
    public IReadOnlyList<Specification>? Specifications { get; init; }

    /// <summary>
    /// Product tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// Product pricing information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public Price? Price { get; init; }

    /// <summary>
    /// Discount price, same shape as <c>price</c>. May be null or absent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discountPrice")]
    public DiscountPrice? DiscountPrice { get; init; }

    /// <summary>
    /// Seller name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seller")]
    public string? Seller { get; init; }

    /// <summary>
    /// Seller logo URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sellerLogoUrl")]
    public string? SellerLogoUrl { get; init; }

    /// <summary>
    /// Product brand name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brandName")]
    public string? BrandName { get; init; }

    /// <summary>
    /// Product rating information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public Rating? Rating { get; init; }

    /// <summary>
    /// Whether price tracking is available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canTrackPrice")]
    public bool? CanTrackPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Product? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductValue.ValueEquals(other.ProductValue)
            && Position.ValueEquals(other.Position)
            && OfferId.ValueEquals(other.OfferId)
            && Url.ValueEquals(other.Url)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Images.ValueEquals(other.Images)
            && Specifications.ValueEquals(other.Specifications)
            && Tags.ValueEquals(other.Tags)
            && Price.ValueEquals(other.Price)
            && DiscountPrice.ValueEquals(other.DiscountPrice)
            && Seller.ValueEquals(other.Seller)
            && SellerLogoUrl.ValueEquals(other.SellerLogoUrl)
            && BrandName.ValueEquals(other.BrandName)
            && Rating.ValueEquals(other.Rating)
            && CanTrackPrice.ValueEquals(other.CanTrackPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductValue);
        hash.AddValue(Position);
        hash.AddValue(OfferId);
        hash.AddValue(Url);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Images);
        hash.AddValue(Specifications);
        hash.AddValue(Tags);
        hash.AddValue(Price);
        hash.AddValue(DiscountPrice);
        hash.AddValue(Seller);
        hash.AddValue(SellerLogoUrl);
        hash.AddValue(BrandName);
        hash.AddValue(Rating);
        hash.AddValue(CanTrackPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
