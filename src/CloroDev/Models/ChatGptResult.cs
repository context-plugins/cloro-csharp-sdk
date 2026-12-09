using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

/// <summary>
/// ChatGPT's response to one prompt
/// </summary>
public record ChatGptResult
{
    /// <summary>
    /// ChatGPT's response text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// Array of sources referenced in the response. Returns empty array when no sources are available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<Source1>? Sources { get; init; }

    /// <summary>
    /// A URL to the full HTML of the response (included when include.html is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    [Format(FormatKind.Uri)]
    public string? Html { get; init; }

    /// <summary>
    /// ChatGPT's response formatted in Markdown (included when include.markdown is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("markdown")]
    public string? Markdown { get; init; }

    /// <summary>
    /// Array of streaming events returned by ChatGPT (included when include.rawResponse is true). With <c>include.shopping</c> on as well, it includes the <c>product_update</c> events fetched for each inline product and shopping-card product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rawResponse")]
    public IReadOnlyList<RawResponse>? RawResponse { get; init; }

    /// <summary>
    /// Array of query fan-out ChatGPT used to generate the response (included when include.searchQueries is true)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchQueries")]
    public IReadOnlyList<string>? SearchQueries { get; init; }

    /// <summary>
    /// Queries ChatGPT sent to its maps tool to build the <c>map</c> entries, deduplicated in first-seen order (included when include.searchQueries is true). Distinct from <c>searchQueries</c>, the web-search fan-out. Empty on responses served through OpenAI's mobile-web format; see <c>legacy</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapSearchQueries")]
    public IReadOnlyList<string>? MapSearchQueries { get; init; }

    /// <summary>
    /// The ChatGPT model used to generate the response. <c>null</c> on responses served through OpenAI's mobile-web format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    /// <summary>
    /// Array of shopping/product cards extracted from the response. The field is omitted entirely from <c>result</c> when <c>include.shopping</c> is <c>false</c> or unset — clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shoppingCards")]
    public IReadOnlyList<ShoppingCard>? ShoppingCards { get; init; }

    /// <summary>
    /// Array of inline products with pricing and offers. The field is omitted entirely from <c>result</c> when <c>include.shopping</c> is <c>false</c> or unset — clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineProducts")]
    public IReadOnlyList<InlineProduct>? InlineProducts { get; init; }

    /// <summary>
    /// Array of entities extracted from the response (when available)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entities")]
    public IReadOnlyList<Entity>? Entities { get; init; }

    /// <summary>
    /// Array of business/place map entries extracted from the response (when available). Items come from ChatGPT's enriched providers (Yelp, Google Business) and use camelCase field names. The full field set is documented at /api-reference/endpoint/chatgpt/map; only the most commonly populated fields are listed here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("map")]
    public IReadOnlyList<Map>? Map { get; init; }

    /// <summary>
    /// One place profile per map entry: the text ChatGPT shows when a place card is opened. Included when both <c>include.maps</c> and <c>legacy</c> are true. A profile that could not be fetched is left out, so the array can be shorter than <c>map</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapsSidebars")]
    public IReadOnlyList<MapsSidebar>? MapsSidebars { get; init; }

    /// <summary>
    /// Array of inline citation pills extracted from the response. These are citations that appear inline within the text. Each entry is one (pill, source) pair; group by <c>citationPillId</c> to recover pill-level structure. An empty array when the answer has no pills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citationPills")]
    public IReadOnlyList<CitationPill1>? CitationPills { get; init; }

    /// <summary>
    /// Array of ads served in the ChatGPT response (included when include.ads is true). OpenAI serves candidate ads but the interface renders at most one; use <c>rendered</c> to identify which were actually shown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyList<Ad1>? Ads { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("followUpForm")]
    public JsonElement? FollowUpForm { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChatGptResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Sources.ValueEquals(other.Sources)
            && Html.ValueEquals(other.Html)
            && Markdown.ValueEquals(other.Markdown)
            && RawResponse.ValueEquals(other.RawResponse)
            && SearchQueries.ValueEquals(other.SearchQueries)
            && MapSearchQueries.ValueEquals(other.MapSearchQueries)
            && Model.ValueEquals(other.Model)
            && ShoppingCards.ValueEquals(other.ShoppingCards)
            && InlineProducts.ValueEquals(other.InlineProducts)
            && Entities.ValueEquals(other.Entities)
            && Map.ValueEquals(other.Map)
            && MapsSidebars.ValueEquals(other.MapsSidebars)
            && CitationPills.ValueEquals(other.CitationPills)
            && Ads.ValueEquals(other.Ads)
            && FollowUpForm.ValueEquals(other.FollowUpForm)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Sources);
        hash.AddValue(Html);
        hash.AddValue(Markdown);
        hash.AddValue(RawResponse);
        hash.AddValue(SearchQueries);
        hash.AddValue(MapSearchQueries);
        hash.AddValue(Model);
        hash.AddValue(ShoppingCards);
        hash.AddValue(InlineProducts);
        hash.AddValue(Entities);
        hash.AddValue(Map);
        hash.AddValue(MapsSidebars);
        hash.AddValue(CitationPills);
        hash.AddValue(Ads);
        hash.AddValue(FollowUpForm);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
