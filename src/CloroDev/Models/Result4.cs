using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// Google search results data
/// </summary>
public record Result4
{
    /// <summary>
    /// Organic search results from Google
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organicResults")]
    public IReadOnlyList<OrganicResult1>? OrganicResults { get; init; }

    /// <summary>
    /// People Also Ask questions from Google
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("peopleAlsoAsk")]
    public IReadOnlyList<PeopleAlsoAsk>? PeopleAlsoAsk { get; init; }

    /// <summary>
    /// Cards from Google's "What people are saying" / "Trending posts and discussions" SERP module. The field is omitted from <c>result</c> when no such module appears on the SERP, so clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("peopleAreSaying")]
    public IReadOnlyList<PeopleAreSaying>? PeopleAreSaying { get; init; }

    /// <summary>
    /// The news articles of Google's "Top stories" block, on desktop and mobile, in page order. Google names the block for the language and the query ("Top stories", "News", "Schlagzeilen"). On mobile, the cards of the story rows that open with a tap are not returned. The field is omitted from <c>result</c> when the block does not appear on the SERP, so clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topStories")]
    public IReadOnlyList<TopStory>? TopStories { get; init; }

    /// <summary>
    /// Cards from Google's Recipes carousel, on desktop and mobile. Only the cards in the page as first loaded are returned. The field is omitted from <c>result</c> when no Recipes carousel appears on the SERP, so clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recipes")]
    public IReadOnlyList<Recipe>? Recipes { get; init; }

    /// <summary>
    /// Places from Google's local pack (the map-backed "3-pack" of local businesses on local-intent queries, e.g. "best pizza in new york city"). The field is omitted from <c>result</c> when no local pack appears on the SERP, so clients should treat it as optional rather than expecting an empty array. Returned on desktop and mobile. Google's separate hotels/travel pack is not surfaced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localResults")]
    public IReadOnlyList<LocalResult>? LocalResults { get; init; }

    /// <summary>
    /// Absolute URL of the local pack's "More places" / "More businesses" control — Google's expanded Local Finder for the query. Returned only alongside <c>localResults</c> when the SERP renders the control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localResultsMoreLink")]
    public string? LocalResultsMoreLink { get; init; }

    /// <summary>
    /// Related search suggestions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedSearches")]
    public IReadOnlyList<RelatedSearch>? RelatedSearches { get; init; }

    /// <summary>
    /// Sponsored ad results from Google search, including text ads (<c>type: RESULT</c>) and shopping-style sponsored cards (<c>type: SHOPPING_CARD</c>) from the right-hand-side and top-of-page carousels and from hotel cards inside text ads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyList<Ad3>? Ads { get; init; }

    /// <summary>
    /// Google AI Overview data (if requested). Omitted when Google shows no AI Overview for the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aioverview")]
    public Aioverview1? Aioverview { get; init; }

    /// <summary>
    /// Shopping product cards extracted from the SERP's organic shopping grids ("Popular products" / "More products"). The field is omitted from <c>result</c> when no shopping section is present, so clients should treat it as optional rather than expecting an empty array. Cards carry no product URL: they open a Google-side overlay rather than an external page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shoppingCards")]
    public IReadOnlyList<ShoppingCard2>? ShoppingCards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeGraph")]
    public KnowledgeGraphVariantZgpizo? KnowledgeGraph { get; init; }

    /// <summary>
    /// Merchant offers from the right-rail product panel. At most one entry, present only when Google shows the panel; no request flag needed. See <see href="/api-reference/endpoint/google/product-results">product results</see>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productResults")]
    public IReadOnlyList<ProductResult>? ProductResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sportsResults")]
    public SportsResultsVariantJeeixr? SportsResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedWebsites")]
    public RelatedWebsitesVariantJlbjib? RelatedWebsites { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineImages")]
    public InlineImagesVariantDamros? InlineImages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("videos")]
    public VideosVariantAdkpxy? Videos { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortVideos")]
    public ShortVideosVariantThynjr? ShortVideos { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weather")]
    public WeatherWithLocation? Weather { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestPosts")]
    public LatestPostsVariantYhkgts? LatestPosts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("financeQuote")]
    public FinanceQuoteVariantNugppl? FinanceQuote { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public EventsVariantMgnkve? Events { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discussionsAndForums")]
    public DiscussionsAndForumsVariantJssvup? DiscussionsAndForums { get; init; }

    /// <summary>
    /// Google's "Things to know" blocks, in page order, on desktop and mobile. Each block lists facets of the query's topic, each a label with a question under it. The field is omitted from <c>result</c> when no such block appears on the SERP, so clients should treat it as optional rather than expecting an empty array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingsToKnow")]
    public IReadOnlyList<ThingsToKnow1>? ThingsToKnow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transitResults")]
    public TransitResultsVariantHfodjm? TransitResults { get; init; }

    /// <summary>
    /// Google's flights blocks, one item for each block, in page order: the Google Flights widget and the airline options, airline websites, route and origins blocks. The key is omitted from <c>result</c> when the SERP has no flights block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flights")]
    public IReadOnlyList<Flight>? Flights { get; init; }

    /// <summary>
    /// Google's hotel blocks, in page order: the hotel pack, More hotels carousels, Hotels in popular areas, and the EU hotel unit and hotel websites (hotels in a sponsored carousel come in <c>ads</c>). The key is omitted from <c>result</c> when the SERP has no hotel block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hotelResults")]
    public IReadOnlyList<HotelResult>? HotelResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stores")]
    public StoresVariantTfprou? Stores { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comparisonShoppingSites")]
    public ComparisonShoppingSitesVariantXblicb? ComparisonShoppingSites { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topSights")]
    public TopSightsVariantTwoirq? TopSights { get; init; }

    /// <summary>
    /// Raw HTML from Google search page (if requested)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public IReadOnlyList<string>? Html { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result4? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganicResults.ValueEquals(other.OrganicResults)
            && PeopleAlsoAsk.ValueEquals(other.PeopleAlsoAsk)
            && PeopleAreSaying.ValueEquals(other.PeopleAreSaying)
            && TopStories.ValueEquals(other.TopStories)
            && Recipes.ValueEquals(other.Recipes)
            && LocalResults.ValueEquals(other.LocalResults)
            && LocalResultsMoreLink.ValueEquals(other.LocalResultsMoreLink)
            && RelatedSearches.ValueEquals(other.RelatedSearches)
            && Ads.ValueEquals(other.Ads)
            && Aioverview.ValueEquals(other.Aioverview)
            && ShoppingCards.ValueEquals(other.ShoppingCards)
            && KnowledgeGraph.ValueEquals(other.KnowledgeGraph)
            && ProductResults.ValueEquals(other.ProductResults)
            && SportsResults.ValueEquals(other.SportsResults)
            && RelatedWebsites.ValueEquals(other.RelatedWebsites)
            && InlineImages.ValueEquals(other.InlineImages)
            && Videos.ValueEquals(other.Videos)
            && ShortVideos.ValueEquals(other.ShortVideos)
            && Weather.ValueEquals(other.Weather)
            && LatestPosts.ValueEquals(other.LatestPosts)
            && FinanceQuote.ValueEquals(other.FinanceQuote)
            && Events.ValueEquals(other.Events)
            && DiscussionsAndForums.ValueEquals(other.DiscussionsAndForums)
            && ThingsToKnow.ValueEquals(other.ThingsToKnow)
            && TransitResults.ValueEquals(other.TransitResults)
            && Flights.ValueEquals(other.Flights)
            && HotelResults.ValueEquals(other.HotelResults)
            && Stores.ValueEquals(other.Stores)
            && ComparisonShoppingSites.ValueEquals(other.ComparisonShoppingSites)
            && TopSights.ValueEquals(other.TopSights)
            && Html.ValueEquals(other.Html)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganicResults);
        hash.AddValue(PeopleAlsoAsk);
        hash.AddValue(PeopleAreSaying);
        hash.AddValue(TopStories);
        hash.AddValue(Recipes);
        hash.AddValue(LocalResults);
        hash.AddValue(LocalResultsMoreLink);
        hash.AddValue(RelatedSearches);
        hash.AddValue(Ads);
        hash.AddValue(Aioverview);
        hash.AddValue(ShoppingCards);
        hash.AddValue(KnowledgeGraph);
        hash.AddValue(ProductResults);
        hash.AddValue(SportsResults);
        hash.AddValue(RelatedWebsites);
        hash.AddValue(InlineImages);
        hash.AddValue(Videos);
        hash.AddValue(ShortVideos);
        hash.AddValue(Weather);
        hash.AddValue(LatestPosts);
        hash.AddValue(FinanceQuote);
        hash.AddValue(Events);
        hash.AddValue(DiscussionsAndForums);
        hash.AddValue(ThingsToKnow);
        hash.AddValue(TransitResults);
        hash.AddValue(Flights);
        hash.AddValue(HotelResults);
        hash.AddValue(Stores);
        hash.AddValue(ComparisonShoppingSites);
        hash.AddValue(TopSights);
        hash.AddValue(Html);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
