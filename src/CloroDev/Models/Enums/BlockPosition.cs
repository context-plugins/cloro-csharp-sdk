using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// Where the ad block is: above the results (<c>top</c>, which includes the shopping carousel), between them (<c>middle</c>), below them (<c>bottom</c>), or in the side rail (<c>rhs</c>)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlockPosition>))]
public sealed class BlockPosition : OpenStringEnum<BlockPosition>
{
    private BlockPosition(string value) : base(value)
    {
    }

    public static readonly BlockPosition Top = new("top");

    public static readonly BlockPosition Middle = new("middle");

    public static readonly BlockPosition Bottom = new("bottom");

    public static readonly BlockPosition Rhs = new("rhs");

    public TResult Match<TResult>(Func<TResult> onTop,
        Func<TResult> onMiddle,
        Func<TResult> onBottom,
        Func<TResult> onRhs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Top => onTop(),
            _ when this == Middle => onMiddle(),
            _ when this == Bottom => onBottom(),
            _ when this == Rhs => onRhs(),
            _ => otherwise(Value)
        };

    public void Match(Action onTop, Action onMiddle, Action onBottom, Action onRhs, Action<string> otherwise)
    {
        if (this == Top) onTop();
        else if (this == Middle) onMiddle();
        else if (this == Bottom) onBottom();
        else if (this == Rhs) onRhs();
        else otherwise(Value);
    }
}
