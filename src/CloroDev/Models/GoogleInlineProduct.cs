using System.Text.Json.Serialization;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

public record GoogleInlineProduct
{
    /// <summary>
    /// Product title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// 1-indexed rank across the <c>inlineProducts</c> array in DOM/render order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    public int? Position { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceGoogleInlineProduct? Price { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oldPrice")]
    public OldPriceGoogleInlineProduct? OldPrice { get; init; }

    /// <summary>
    /// Merchant/store name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("store")]
    public string? Store { get; init; }

    /// <summary>
    /// Average rating out of 5, from Google's product data. Absent when Google shows no rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public double? Rating { get; init; }

    /// <summary>
    /// Product image URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnail")]
    [Format(FormatKind.Uri)]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// Direct product URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productLink")]
    [Format(FormatKind.Uri)]
    public string? ProductLink { get; init; }

    /// <summary>
    /// Token for <see href="/api-reference/endpoint/google/product"><c>POST /v1/monitor/google/product</c></see>, which returns the product panel that this product opens. Expires five minutes after the scrape. Present only when the product links to a Google product panel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productResultToken")]
    public string? ProductResultToken { get; init; }

    /// <summary>
    /// Google's ID for the product, read from <c>productLink</c>. The same product has the same value in <c>shoppingCards</c>, <c>inlineProducts</c> and <c>productResults</c> of one response. Google can change the value between responses, so do not use it to identify a product over time. Absent when the link from Google has no ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productDocid")]
    public string? ProductDocid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
