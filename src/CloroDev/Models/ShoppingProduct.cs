using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

/// <summary>
/// Individual product information
/// </summary>
public record ShoppingProduct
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
    /// Product page URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// Product description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// gpt-6 product card with no listing: the line under the card title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; init; }

    /// <summary>
    /// gpt-6 product card: the "Label: value" lines of the card, such as "Best for: ..."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// gpt-6 product card: the <c>citationPillId</c> of each citation chip in the card. The pills are in <c>result.citationPills</c>; look them up by <c>citationPillId</c>. Omitted when the card has no citation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citationPillIds")]
    public IReadOnlyList<int>? CitationPillIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public Kind? Kind { get; init; }

    /// <summary>
    /// Inline product: the category that ChatGPT gives to the entity in the card title, such as <c>brand</c>, <c>software</c>, <c>local_business</c> or <c>tv_show</c>. ChatGPT sets the values, and new values can occur. <c>null</c> when the card title has no entity. Not on shopping card products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityCategory")]
    public string? EntityCategory { get; init; }

    /// <summary>
    /// Inline product: the merchant links on the call-to-action lines of the gpt-6 product card, such as "Acheter chez TennisPro". A citation chip, an offer of the product sheet and a link in the card text are not call-to-action links. An empty array when the card has no call-to-action line, and on an inline product that is not a gpt-6 card. Not on shopping card products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ctaLinks")]
    public IReadOnlyList<CtaLink>? CtaLinks { get; init; }

    /// <summary>
    /// Current price. On a gpt-6 card with no listing, the price text of the card. A line with no currency, such as a rating or an address, is not a price.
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
    /// Product rating (0-5)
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
    /// Product image URLs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image_urls")]
    public IReadOnlyList<string>? ImageUrls { get; init; }

    /// <summary>
    /// Product identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Product variants (size, color, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variants")]
    public JsonElement? Variants { get; init; }

    /// <summary>
    /// Shopping offers with pricing details from different merchants
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offers")]
    public IReadOnlyList<ShoppingOffer>? Offers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating_grouped_citation")]
    public RatingGroupedCitationVariantZrdppf? RatingGroupedCitation { get; init; }

    /// <summary>
    /// Data provider identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// List of data providers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providers")]
    public IReadOnlyList<string>? Providers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_lookup_key")]
    public ProductLookupKeyVariantSbtlau? ProductLookupKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_lookup_data")]
    public ProductLookupDataVariantMacssy? ProductLookupData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showcase_metadata")]
    public ShowcaseMetadataVariantHlobdb? ShowcaseMetadata { get; init; }

    /// <summary>
    /// Whether to show price disclosure
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("show_price_disclosure")]
    public bool? ShowPriceDisclosure { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analytics_meta")]
    public AnalyticsMetaVariantSvgbpx? AnalyticsMeta { get; init; }

    /// <summary>
    /// Sources of product metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata_sources")]
    public IReadOnlyList<string>? MetadataSources { get; init; }

    /// <summary>
    /// UUID for product event tracking
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_event_uuid")]
    public string? ProductEventUuid { get; init; }

    /// <summary>
    /// Broad shopping query ChatGPT generated for this product (extracted from product_lookup_key.data). Useful for understanding the search intent behind the recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedProductQuery")]
    public string? GeneratedProductQuery { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productDetails")]
    public ProductDetailsVariantOhrifp? ProductDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ShoppingProduct? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Position.ValueEquals(other.Position)
            && Url.ValueEquals(other.Url)
            && Description.ValueEquals(other.Description)
            && Subtitle.ValueEquals(other.Subtitle)
            && Attributes.ValueEquals(other.Attributes)
            && CitationPillIds.ValueEquals(other.CitationPillIds)
            && Kind.ValueEquals(other.Kind)
            && EntityCategory.ValueEquals(other.EntityCategory)
            && CtaLinks.ValueEquals(other.CtaLinks)
            && Price.ValueEquals(other.Price)
            && FeaturedTag.ValueEquals(other.FeaturedTag)
            && Rating.ValueEquals(other.Rating)
            && NumReviews.ValueEquals(other.NumReviews)
            && ImageUrls.ValueEquals(other.ImageUrls)
            && Id.ValueEquals(other.Id)
            && Variants.ValueEquals(other.Variants)
            && Offers.ValueEquals(other.Offers)
            && RatingGroupedCitation.ValueEquals(other.RatingGroupedCitation)
            && Provider.ValueEquals(other.Provider)
            && Providers.ValueEquals(other.Providers)
            && ProductLookupKey.ValueEquals(other.ProductLookupKey)
            && ProductLookupData.ValueEquals(other.ProductLookupData)
            && ShowcaseMetadata.ValueEquals(other.ShowcaseMetadata)
            && ShowPriceDisclosure.ValueEquals(other.ShowPriceDisclosure)
            && AnalyticsMeta.ValueEquals(other.AnalyticsMeta)
            && MetadataSources.ValueEquals(other.MetadataSources)
            && ProductEventUuid.ValueEquals(other.ProductEventUuid)
            && GeneratedProductQuery.ValueEquals(other.GeneratedProductQuery)
            && ProductDetails.ValueEquals(other.ProductDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Position);
        hash.AddValue(Url);
        hash.AddValue(Description);
        hash.AddValue(Subtitle);
        hash.AddValue(Attributes);
        hash.AddValue(CitationPillIds);
        hash.AddValue(Kind);
        hash.AddValue(EntityCategory);
        hash.AddValue(CtaLinks);
        hash.AddValue(Price);
        hash.AddValue(FeaturedTag);
        hash.AddValue(Rating);
        hash.AddValue(NumReviews);
        hash.AddValue(ImageUrls);
        hash.AddValue(Id);
        hash.AddValue(Variants);
        hash.AddValue(Offers);
        hash.AddValue(RatingGroupedCitation);
        hash.AddValue(Provider);
        hash.AddValue(Providers);
        hash.AddValue(ProductLookupKey);
        hash.AddValue(ProductLookupData);
        hash.AddValue(ShowcaseMetadata);
        hash.AddValue(ShowPriceDisclosure);
        hash.AddValue(AnalyticsMeta);
        hash.AddValue(MetadataSources);
        hash.AddValue(ProductEventUuid);
        hash.AddValue(GeneratedProductQuery);
        hash.AddValue(ProductDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
