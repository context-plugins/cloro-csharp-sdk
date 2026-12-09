using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// Inline product: what the card is. <c>product</c>: a shop product. It has a listing (<c>id</c>, <c>offers</c>) or a product reference in the ChatGPT answer. <c>entity</c>: a card whose title is a named entity in the ChatGPT answer, such as a brand, a company, a software or a TV show. <c>row</c>: any other card, such as "Coffee capsules". Not on shopping card products.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed class Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind Product = new("product");

    public static readonly Kind Entity = new("entity");

    public static readonly Kind Row = new("row");

    public TResult Match<TResult>(Func<TResult> onProduct,
        Func<TResult> onEntity,
        Func<TResult> onRow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Product => onProduct(),
            _ when this == Entity => onEntity(),
            _ when this == Row => onRow(),
            _ => otherwise(Value)
        };

    public void Match(Action onProduct, Action onEntity, Action onRow, Action<string> otherwise)
    {
        if (this == Product) onProduct();
        else if (this == Entity) onEntity();
        else if (this == Row) onRow();
        else otherwise(Value);
    }
}
