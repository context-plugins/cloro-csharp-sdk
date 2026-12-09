using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;
using CloroDev.Core.Validation;
using CloroDev.Core.Validation.Attributes;

namespace CloroDev.Models;

public record V1MonitorGoogleRequest
{
    /// <summary>
    /// The search query to execute on Google. Required unless you supply 'url' instead — the two are mutually exclusive.
    /// </summary>
    [JsonPropertyName("query")]
    [StringLength(10000, MinimumLength = 1)]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A complete Google web search URL to run instead of building the request from 'query' and the targeting fields. Must be an absolute http(s) URL on a Google web search host (google.com, google.co.uk, www.google.de, ...), with the path '/search' and a non-empty 'q'. Mutually exclusive with 'query', 'location', 'uule' and 'pages' — the URL owns those values. cloro applies a fixed set of query parameters — 'q', 'gl', 'hl', 'uule', 'num' (read as result depth), 'start', 'tbs', 'safe' and 'udm' (only udm=14; cloro drops any other udm) — and drops anything else. URLs carrying 'tbm' are rejected, because they target a Google vertical with its own endpoint and pricing (use POST /v1/monitor/google/news for tbm=nws).
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    public required JsonElement Country { get; init; }

    /// <summary>
    /// Alternative to <c>country</c>, using Google's own parameter name for the result geography. Same ISO 3166-1 alpha-2 codes, accepted in either case (<c>us</c> or <c>US</c>), and must be a country the endpoint supports — see <c>GET /v1/countries</c>. Provide <c>country</c> or <c>gl</c>; sending both with different values is a <c>400</c>.
    /// </summary>
    [JsonPropertyName("gl")]
    public required string Gl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Interface language, as Google's own <c>hl</c> parameter (e.g. <c>en</c>, <c>de</c>, <c>pt-BR</c>). Free-form and case-insensitive — Google owns the list of codes. Overrides the language cloro derives from the country, so the interface language and the result geography can differ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hl")]
    public string? Hl { get; init; }

    /// <summary>
    /// Google canonical location name for geo-targeted results, in comma-separated format: 'City,Region,Country' (see https://developers.google.com/google-ads/api/reference/data/geotargets for all ~100,000 supported locations). Use alongside 'country' for city-level precision. Mutually exclusive with 'uule' — provide one or the other, not both. Cannot be combined with 'url'. When both <c>location</c> and <c>uule</c> are omitted, cloro pins results to the country's canonical location (e.g. <c>Portugal</c> for <c>PT</c>) where it has one; otherwise Google geolocates from the proxy's exit IP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Pre-encoded Google UULE string for precise geo-targeting. Use this when you have a pre-built UULE value instead of a location name. Mutually exclusive with 'location' — provide one or the other, not both. Cannot be combined with 'url'; put 'uule' in the URL's query string instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uule")]
    public string? Uule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("device")]
    public JsonElement? Device { get; init; }

    /// <summary>
    /// Number of search results pages to scrape (1-10). Paid add-on: +2 credits per page after the first (<see href="/guides/providers#google-search-multi-page-pricing">pricing</see>). Cannot be combined with 'url' — in that shape, depth comes from the URL's 'num' (rounded up to whole pages of 10, capped at 10 pages).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pages")]
    [Minimum(1)]
    [Maximum(10)]
    public int? Pages { get; init; } = 1;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udm")]
    public JsonElement? Udm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("include")]
    public IncludeWithAioverview? Include { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1MonitorGoogleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Query.ValueEquals(other.Query)
            && Url.ValueEquals(other.Url)
            && Country.ValueEquals(other.Country)
            && Gl.ValueEquals(other.Gl)
            && Hl.ValueEquals(other.Hl)
            && Location.ValueEquals(other.Location)
            && Uule.ValueEquals(other.Uule)
            && Device.ValueEquals(other.Device)
            && Pages.ValueEquals(other.Pages)
            && Udm.ValueEquals(other.Udm)
            && Include.ValueEquals(other.Include)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Query);
        hash.AddValue(Url);
        hash.AddValue(Country);
        hash.AddValue(Gl);
        hash.AddValue(Hl);
        hash.AddValue(Location);
        hash.AddValue(Uule);
        hash.AddValue(Device);
        hash.AddValue(Pages);
        hash.AddValue(Udm);
        hash.AddValue(Include);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
