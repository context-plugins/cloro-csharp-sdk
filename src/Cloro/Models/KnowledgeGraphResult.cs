using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models;

/// <summary>
/// Google's Knowledge Graph panel for the queried entity. Omitted from <c>result</c> when no Knowledge Graph panel appears on the SERP — treat it as optional rather than expecting null.
/// </summary>
public record KnowledgeGraphResult
{
    /// <summary>
    /// Entity name as shown in the panel header
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Entity category label as rendered by Google (e.g. "American rapper", "French museum"). Free-form string, not an enum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Google Knowledge Graph ID for the entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kgmid")]
    public string? Kgmid { get; init; }

    /// <summary>
    /// Short description of the entity (may be sourced from Wikipedia or Google's own knowledge base)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// URL of the entity's image as served by Google
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Official website URL for the entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    public string? Website { get; init; }

    /// <summary>
    /// Menu URL — present for restaurants and food businesses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("menu")]
    public string? Menu { get; init; }

    /// <summary>
    /// Trailer URL — present for films and TV shows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trailer")]
    public string? Trailer { get; init; }

    /// <summary>
    /// Attribution source for the entity description (typically Wikipedia)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public SourceKnowledgeGraphResult? Source { get; init; }

    /// <summary>
    /// Factual key-value pairs extracted from the panel (e.g. born, genre, label). Keys are free-form strings as rendered by Google.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// Social media and external profile links for the entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profiles")]
    public IReadOnlyList<ProfileKnowledgeGraph>? Profiles { get; init; }

    /// <summary>
    /// Related entities that users also search for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("peopleAlsoSearchFor")]
    public IReadOnlyList<PeopleAlsoSearchForKnowledgeGraph>? PeopleAlsoSearchFor { get; init; }

    /// <summary>
    /// "Things to know" topic clusters extracted from the panel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingsToKnow")]
    public IReadOnlyList<ThingsToKnow>? ThingsToKnow { get; init; }

    /// <summary>
    /// Review platform ratings (e.g. Rotten Tomatoes, IMDb) — present for films and TV shows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ratings")]
    public IReadOnlyList<RatingKnowledgeGraphVariantGtncie>? Ratings { get; init; }

    /// <summary>
    /// Streaming platform links for films and TV shows
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamingOptions")]
    public IReadOnlyList<StreamingOptionKnowledgeGraph>? StreamingOptions { get; init; }

    /// <summary>
    /// Web ratings from review platforms — present for local businesses (e.g. Google, Tripadvisor, Yelp)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webRatings")]
    public IReadOnlyList<WebRatingKnowledgeGraph>? WebRatings { get; init; }

    /// <summary>
    /// Statistics card — present for sports teams, organizations, and similar entities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statsCard")]
    public StatsCard? StatsCard { get; init; }

    /// <summary>
    /// Recent social media posts from the entity's official accounts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("socialPosts")]
    public IReadOnlyList<SocialPostKnowledgeGraph>? SocialPosts { get; init; }

    /// <summary>
    /// Notable alumni — present for universities and educational institutions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notableAlumni")]
    public IReadOnlyList<NotableAlumnusKnowledgeGraph>? NotableAlumni { get; init; }

    /// <summary>
    /// Contact and ordering links — present for local businesses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public IReadOnlyList<ContactKnowledgeGraph>? Contact { get; init; }

    /// <summary>
    /// Current weather — present for geographic entities (cities, regions)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weather")]
    public Weather? Weather { get; init; }

    /// <summary>
    /// Aggregate star rating — present for local businesses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating")]
    public RatingWithRating? Rating { get; init; }

    /// <summary>
    /// Admission options — present for museums, parks, and ticketed venues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("admission")]
    public IReadOnlyList<AdmissionKnowledgeGraph>? Admission { get; init; }

    /// <summary>
    /// Notable artworks — present for artists and art institutions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artworks")]
    public IReadOnlyList<ArtworkKnowledgeGraph>? Artworks { get; init; }

    /// <summary>
    /// True when Google surfaces a 3D model viewer for the entity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has3dModel")]
    public bool? Has3DModel { get; init; }

    /// <summary>
    /// Hotel booking options — present for hotel entities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hotelOptions")]
    public IReadOnlyList<HotelOptionKnowledgeGraph>? HotelOptions { get; init; }

    /// <summary>
    /// Trending products — present for retail brands
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trendingProducts")]
    public IReadOnlyList<TrendingProductKnowledgeGraph>? TrendingProducts { get; init; }

    /// <summary>
    /// Merchant or brand video content — present for retail businesses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantVideos")]
    public IReadOnlyList<MerchantVideoKnowledgeGraph>? MerchantVideos { get; init; }

    /// <summary>
    /// Music streaming platform links — present for musicians and musical acts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenOn")]
    public IReadOnlyList<ListenOnKnowledgeGraph>? ListenOn { get; init; }

    /// <summary>
    /// Google's <c>/goto</c> redirect for this link, in the absolute form <c>POST /v1/monitor/google/goto</c> accepts. Present only when Google served the link as a redirect. The sibling link field holds the destination cloro resolved it to, or is empty, missing or a <c>google.com/goto</c> URL when the link is not resolved yet. In that case, resolve this value with <c>POST /v1/monitor/google/goto</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectLink")]
    public string? RedirectLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KnowledgeGraphResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Type.ValueEquals(other.Type)
            && Kgmid.ValueEquals(other.Kgmid)
            && Description.ValueEquals(other.Description)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Website.ValueEquals(other.Website)
            && Menu.ValueEquals(other.Menu)
            && Trailer.ValueEquals(other.Trailer)
            && Source.ValueEquals(other.Source)
            && Attributes.ValueEquals(other.Attributes)
            && Profiles.ValueEquals(other.Profiles)
            && PeopleAlsoSearchFor.ValueEquals(other.PeopleAlsoSearchFor)
            && ThingsToKnow.ValueEquals(other.ThingsToKnow)
            && Ratings.ValueEquals(other.Ratings)
            && StreamingOptions.ValueEquals(other.StreamingOptions)
            && WebRatings.ValueEquals(other.WebRatings)
            && StatsCard.ValueEquals(other.StatsCard)
            && SocialPosts.ValueEquals(other.SocialPosts)
            && NotableAlumni.ValueEquals(other.NotableAlumni)
            && Contact.ValueEquals(other.Contact)
            && Weather.ValueEquals(other.Weather)
            && Rating.ValueEquals(other.Rating)
            && Admission.ValueEquals(other.Admission)
            && Artworks.ValueEquals(other.Artworks)
            && Has3DModel.ValueEquals(other.Has3DModel)
            && HotelOptions.ValueEquals(other.HotelOptions)
            && TrendingProducts.ValueEquals(other.TrendingProducts)
            && MerchantVideos.ValueEquals(other.MerchantVideos)
            && ListenOn.ValueEquals(other.ListenOn)
            && RedirectLink.ValueEquals(other.RedirectLink)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Type);
        hash.AddValue(Kgmid);
        hash.AddValue(Description);
        hash.AddValue(ImageUrl);
        hash.AddValue(Website);
        hash.AddValue(Menu);
        hash.AddValue(Trailer);
        hash.AddValue(Source);
        hash.AddValue(Attributes);
        hash.AddValue(Profiles);
        hash.AddValue(PeopleAlsoSearchFor);
        hash.AddValue(ThingsToKnow);
        hash.AddValue(Ratings);
        hash.AddValue(StreamingOptions);
        hash.AddValue(WebRatings);
        hash.AddValue(StatsCard);
        hash.AddValue(SocialPosts);
        hash.AddValue(NotableAlumni);
        hash.AddValue(Contact);
        hash.AddValue(Weather);
        hash.AddValue(Rating);
        hash.AddValue(Admission);
        hash.AddValue(Artworks);
        hash.AddValue(Has3DModel);
        hash.AddValue(HotelOptions);
        hash.AddValue(TrendingProducts);
        hash.AddValue(MerchantVideos);
        hash.AddValue(ListenOn);
        hash.AddValue(RedirectLink);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
