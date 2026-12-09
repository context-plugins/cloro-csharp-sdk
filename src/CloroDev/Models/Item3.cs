using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

public record Item3
{
    /// <summary>
    /// Position within the block (1-indexed)
    /// </summary>
    [JsonPropertyName("position")]
    public required double Position { get; init; }

    /// <summary>
    /// Name of the event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Google Knowledge Graph id of the event. Use it to match an event across queries and devices, or to tell apart two events with the same name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kgmid")]
    public string? Kgmid { get; init; }

    /// <summary>
    /// Date label as shown (e.g. "Sat, Nov 14", "Tomorrow", "Nov 19")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    /// <summary>
    /// Date line as shown, with the start time when Google shows one
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Venue of the event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// City or district of the venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Short description shown on the card (e.g. "5K road race")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// URL of Google's image of the event. Omitted when the page puts the image inline instead of a link to it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public PriceVariantZxlcoe? Price { get; init; }

    /// <summary>
    /// The row's ticket sellers, in page order, including the ones the user sees when the row is opened. A row with many sellers can hold more links than cloro resolves for one page. A ticket whose link is not resolved has an empty <c>link</c>: pass its <c>redirectLink</c> to <c>POST /v1/monitor/google/goto</c> to get the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickets")]
    public IReadOnlyList<Ticket>? Tickets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Item3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Position.ValueEquals(other.Position)
            && Title.ValueEquals(other.Title)
            && Kgmid.ValueEquals(other.Kgmid)
            && Date.ValueEquals(other.Date)
            && DateTime.ValueEquals(other.DateTime)
            && Venue.ValueEquals(other.Venue)
            && Location.ValueEquals(other.Location)
            && Description.ValueEquals(other.Description)
            && Thumbnail.ValueEquals(other.Thumbnail)
            && Price.ValueEquals(other.Price)
            && Tickets.ValueEquals(other.Tickets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Position);
        hash.AddValue(Title);
        hash.AddValue(Kgmid);
        hash.AddValue(Date);
        hash.AddValue(DateTime);
        hash.AddValue(Venue);
        hash.AddValue(Location);
        hash.AddValue(Description);
        hash.AddValue(Thumbnail);
        hash.AddValue(Price);
        hash.AddValue(Tickets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
