using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models.AnyOf;

/// <summary>
/// Include the AI Overview, Bing's AI summary at the top of the results page, as <c>result.aioverview</c>. <c>true</c>, <c>{}</c> and <c>{"markdown": false}</c> return it without <c>markdown</c>. Send <c>{"markdown": true}</c> to also get <c>result.aioverview.markdown</c>. Paid add-on: +2 credits (<see href="/guides/providers#provider-list-and-base-costs">pricing</see>).
/// </summary>
[JsonConverter(typeof(AioverviewInclude5Converter))]
public record AioverviewInclude5
{
    private readonly Optional<bool> _boolValue;

    private readonly Optional<Aioverview3> _aioverview3Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private AioverviewInclude5(Optional<bool> boolValue,
        Optional<Aioverview3> aioverview3Value,
        Optional<UnknownArm> unknownValue)
    {
        _boolValue = boolValue;
        _aioverview3Value = aioverview3Value;
        _unknownValue = unknownValue;
    }

    public static AioverviewInclude5 Bool(bool value) => new(Optional<bool>.Some(value), default, default);

    public static AioverviewInclude5 Aioverview3(Aioverview3 value) =>
        new(default, Optional<Aioverview3>.Some(value), default);

    internal static AioverviewInclude5 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBool(out bool value) => _boolValue.TryGetValue(out value);

    public bool TryGetAioverview3([NotNullWhen(true)] out Aioverview3? value) =>
        _aioverview3Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AioverviewInclude5(bool value) => Bool(value);

    public static implicit operator AioverviewInclude5(Aioverview3 value) => Aioverview3(value);

    public TResult Match<TResult>(Func<bool, TResult> onBool,
        Func<Aioverview3, TResult> onAioverview3,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBool(out var boolValue) => onBool(boolValue),
            _ when TryGetAioverview3(out var aioverview3Value) => onAioverview3(aioverview3Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AioverviewInclude5)} holds no value.")
        };

    public void Match(Action<bool> onBool, Action<Aioverview3> onAioverview3, Action<JsonElement> otherwise)
    {
        if (TryGetBool(out var boolValue)) onBool(boolValue);
        else if (TryGetAioverview3(out var aioverview3Value)) onAioverview3(aioverview3Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AioverviewInclude5)} holds no value.");
    }

    public virtual bool Equals(AioverviewInclude5? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBool(out var value) => other.TryGetBool(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAioverview3(out var value) => other.TryGetAioverview3(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetBool(out var boolValue))
        {
            hash.Add(0);
            hash.AddValue(boolValue);
        }
        else if (TryGetAioverview3(out var aioverview3Value))
        {
            hash.Add(1);
            hash.AddValue(aioverview3Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AioverviewInclude5Converter : JsonConverter<AioverviewInclude5>
{
    public override AioverviewInclude5 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<bool>(root, options, out var boolValue))
        {
            return AioverviewInclude5.Bool(boolValue);
        }
        if (JsonSerializer.TryDeserialize<Aioverview3>(root, options, out var aioverview3Value))
        {
            return AioverviewInclude5.Aioverview3(aioverview3Value);
        }
        return AioverviewInclude5.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AioverviewInclude5 value, JsonSerializerOptions options)
    {
        if (value.TryGetBool(out var boolValue))
        {
            JsonSerializer.Serialize(writer, boolValue, options);
        }
        else if (value.TryGetAioverview3(out var aioverview3Value))
        {
            JsonSerializer.Serialize(writer, aioverview3Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AioverviewInclude5)} contains no valid value to serialize.");
        }
    }
}
