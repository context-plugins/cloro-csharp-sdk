using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// <c>SHOPPING_CARD</c> for a card of the sponsored product carousel, <c>RESULT</c> for a text ad
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum ShoppingCard = new("SHOPPING_CARD");

    public static readonly TypeEnum Result = new("RESULT");

    public TResult Match<TResult>(Func<TResult> onShoppingCard,
        Func<TResult> onResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ShoppingCard => onShoppingCard(),
            _ when this == Result => onResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onShoppingCard, Action onResult, Action<string> otherwise)
    {
        if (this == ShoppingCard) onShoppingCard();
        else if (this == Result) onResult();
        else otherwise(Value);
    }
}
