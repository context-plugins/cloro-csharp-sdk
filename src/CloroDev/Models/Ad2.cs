using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;
using CloroDev.Models.Enums;

namespace CloroDev.Models;

public record Ad2
{
    /// <summary>
    /// Position of the ad among the ads of the same <c>blockPosition</c> and <c>type</c> (1-indexed)
    /// </summary>
    [JsonPropertyName("position")]
    public required double Position { get; init; }

    [JsonPropertyName("blockPosition")]
    public required BlockPosition BlockPosition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public required Type3 Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Ad title. For a shopping card, the full product title
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL that the ad leads to, decoded from Bing's click-tracking URL. It can be a tracking URL of the advertiser
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Results page of the ad. Always 1
    /// </summary>
    [JsonPropertyName("page")]
    public required double Page { get; init; }

    /// <summary>
    /// URL as the text ad displays it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayedUrl")]
    public string? DisplayedUrl { get; init; }

    /// <summary>
    /// Domain of the advertiser, from <c>displayedUrl</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// Ad text of a text ad, without the "Sponsored" label
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Star rating (0–5) that a text ad shows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Review count as the text ad shows it, in the language of the page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public string? Reviews { get; init; }

    /// <summary>
    /// Sitelinks under a text ad
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sitelinks")]
    public IReadOnlyList<Sitelink1>? Sitelinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceAd2? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oldPrice")]
    public OldPriceAd2? OldPrice { get; init; }

    /// <summary>
    /// Merchant or dealer on a shopping card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("store")]
    public string? Store { get; init; }

    /// <summary>
    /// Label of a side-rail carousel, as Bing shows it. Omitted for text ads and for the shopping carousel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ad2? other)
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
            && Rating.ValueEquals(other.Rating)
            && Reviews.ValueEquals(other.Reviews)
            && Sitelinks.ValueEquals(other.Sitelinks)
            && Price.ValueEquals(other.Price)
            && OldPrice.ValueEquals(other.OldPrice)
            && Store.ValueEquals(other.Store)
            && Category.ValueEquals(other.Category)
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
        hash.AddValue(Rating);
        hash.AddValue(Reviews);
        hash.AddValue(Sitelinks);
        hash.AddValue(Price);
        hash.AddValue(OldPrice);
        hash.AddValue(Store);
        hash.AddValue(Category);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
