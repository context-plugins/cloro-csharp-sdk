using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;
using Cloro.Core.Validation;
using Cloro.Core.Validation.Attributes;

namespace Cloro.Models;

public record StoreProductResult2
{
    /// <summary>
    /// Merchant name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Merchant product URL, passed through from Google verbatim
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public string? Link { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    /// <summary>
    /// Offer price. Omitted when the displayed text can't be parsed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceStore? Price { get; init; }

    /// <summary>
    /// Installment terms as displayed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("installments")]
    public string? Installments { get; init; }

    /// <summary>
    /// Merchant's listing title, naming the exact SKU sold
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Merchant badges in display order, such as stock status, delivery promise and returns window
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buyingOptions")]
    public IReadOnlyList<string>? BuyingOptions { get; init; }

    /// <summary>
    /// Merchant logo URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo")]
    [Format(FormatKind.Uri)]
    public string? Logo { get; init; }

    /// <summary>
    /// Shipping cost or promise as displayed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shipping")]
    public string? Shipping { get; init; }

    /// <summary>
    /// Item condition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public string? Condition { get; init; }

    /// <summary>
    /// Merchant rating
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Merchant review count, abbreviated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reviews")]
    public string? Reviews { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StoreProductResult2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Link.ValueEquals(other.Link)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && Price.ValueEquals(other.Price)
            && Installments.ValueEquals(other.Installments)
            && Description.ValueEquals(other.Description)
            && BuyingOptions.ValueEquals(other.BuyingOptions)
            && Logo.ValueEquals(other.Logo)
            && Shipping.ValueEquals(other.Shipping)
            && Condition.ValueEquals(other.Condition)
            && Rating.ValueEquals(other.Rating)
            && Reviews.ValueEquals(other.Reviews)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Link);
        hash.AddValue(RedirectLink);
        hash.AddValue(Price);
        hash.AddValue(Installments);
        hash.AddValue(Description);
        hash.AddValue(BuyingOptions);
        hash.AddValue(Logo);
        hash.AddValue(Shipping);
        hash.AddValue(Condition);
        hash.AddValue(Rating);
        hash.AddValue(Reviews);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
