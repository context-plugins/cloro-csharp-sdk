using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// <c>RESULT</c> for a text ad. <c>SHOPPING_CARD</c> for a card in a shopping carousel or in a side-rail carousel (for example tours or vehicles)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type3>))]
public sealed class Type3 : OpenStringEnum<Type3>
{
    private Type3(string value) : base(value)
    {
    }

    public static readonly Type3 Result = new("RESULT");

    public static readonly Type3 ShoppingCard = new("SHOPPING_CARD");

    public TResult Match<TResult>(Func<TResult> onResult,
        Func<TResult> onShoppingCard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Result => onResult(),
            _ when this == ShoppingCard => onShoppingCard(),
            _ => otherwise(Value)
        };

    public void Match(Action onResult, Action onShoppingCard, Action<string> otherwise)
    {
        if (this == Result) onResult();
        else if (this == ShoppingCard) onShoppingCard();
        else otherwise(Value);
    }
}
