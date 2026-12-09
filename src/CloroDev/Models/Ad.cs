using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record Ad
{
    /// <summary>
    /// 1-based position of the ad in its block: the product carousel or the text ads
    /// </summary>
    [JsonPropertyName("position")]
    public required int Position { get; init; }

    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Product name or ad headline
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The page that the ad opens, taken from Bing's ad link without opening it. It can be the advertiser's tracking link.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Shop or advertiser name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("store")]
    public string? Store { get; init; }

    /// <summary>
    /// Header of the product carousel, in the page language. <c>SHOPPING_CARD</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// URL as shown in the text ad. <c>RESULT</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayedUrl")]
    public string? DisplayedUrl { get; init; }

    /// <summary>
    /// Host of <c>url</c>, without <c>www.</c>. <c>RESULT</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// Ad text. <c>RESULT</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Product image, or the image of a text ad that has one
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceAd? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oldPrice")]
    public OldPriceAd? OldPrice { get; init; }

    /// <summary>
    /// Badge on the product image
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promoLabel")]
    public string? PromoLabel { get; init; }

    /// <summary>
    /// Star rating out of 5
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Number of reviews as shown
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public string? Reviews { get; init; }

    /// <summary>
    /// Other lines of the ad as shown, in the page language
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    /// <summary>
    /// Links under the text ad. <c>RESULT</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sitelinks")]
    public IReadOnlyList<Sitelink>? Sitelinks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ad? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Url.ValueEquals(other.Url)
            && Store.ValueEquals(other.Store)
            && Category.ValueEquals(other.Category)
            && DisplayedUrl.ValueEquals(other.DisplayedUrl)
            && Domain.ValueEquals(other.Domain)
            && Description.ValueEquals(other.Description)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Price.ValueEquals(other.Price)
            && OldPrice.ValueEquals(other.OldPrice)
            && PromoLabel.ValueEquals(other.PromoLabel)
            && Rating.ValueEquals(other.Rating)
            && Reviews.ValueEquals(other.Reviews)
            && Extensions.ValueEquals(other.Extensions)
            && Sitelinks.ValueEquals(other.Sitelinks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Url);
        hash.AddValue(Store);
        hash.AddValue(Category);
        hash.AddValue(DisplayedUrl);
        hash.AddValue(Domain);
        hash.AddValue(Description);
        hash.AddValue(ImageUrl);
        hash.AddValue(Price);
        hash.AddValue(OldPrice);
        hash.AddValue(PromoLabel);
        hash.AddValue(Rating);
        hash.AddValue(Reviews);
        hash.AddValue(Extensions);
        hash.AddValue(Sitelinks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
