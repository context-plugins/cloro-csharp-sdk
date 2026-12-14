using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

[JsonConverter(typeof(AiModeMonitorRequest2AnyOfConverter))]
public record AiModeMonitorRequest2AnyOf
{
    private readonly Optional<AiModeMonitorRequest2> _aiModeMonitorRequest2Value;

    private readonly Optional<AiModeMonitorRequest2WithOptionalCountry> _aiModeMonitorRequest2WithOptionalCountryValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AiModeMonitorRequest2AnyOf(Optional<AiModeMonitorRequest2> aiModeMonitorRequest2Value,
        Optional<AiModeMonitorRequest2WithOptionalCountry> aiModeMonitorRequest2WithOptionalCountryValue,
        Optional<UnknownArm> unknownValue)
    {
        _aiModeMonitorRequest2Value = aiModeMonitorRequest2Value;
        _aiModeMonitorRequest2WithOptionalCountryValue = aiModeMonitorRequest2WithOptionalCountryValue;
        _unknownValue = unknownValue;
    }

    public static AiModeMonitorRequest2AnyOf AiModeMonitorRequest2(AiModeMonitorRequest2 value) =>
        new(Optional<AiModeMonitorRequest2>.Some(value), default, default);

    public static AiModeMonitorRequest2AnyOf AiModeMonitorRequest2WithOptionalCountry(AiModeMonitorRequest2WithOptionalCountry value) =>
        new(default, Optional<AiModeMonitorRequest2WithOptionalCountry>.Some(value), default);

    internal static AiModeMonitorRequest2AnyOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAiModeMonitorRequest2([NotNullWhen(true)] out AiModeMonitorRequest2? value) =>
        _aiModeMonitorRequest2Value.TryGetValue(out value);

    public bool TryGetAiModeMonitorRequest2WithOptionalCountry([NotNullWhen(true)] out AiModeMonitorRequest2WithOptionalCountry? value) =>
        _aiModeMonitorRequest2WithOptionalCountryValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AiModeMonitorRequest2AnyOf(AiModeMonitorRequest2 value) =>
        AiModeMonitorRequest2(value);

    public static implicit operator AiModeMonitorRequest2AnyOf(AiModeMonitorRequest2WithOptionalCountry value) =>
        AiModeMonitorRequest2WithOptionalCountry(value);

    public TResult Match<TResult>(Func<AiModeMonitorRequest2, TResult> onAiModeMonitorRequest2,
        Func<AiModeMonitorRequest2WithOptionalCountry, TResult> onAiModeMonitorRequest2WithOptionalCountry,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAiModeMonitorRequest2(out var aiModeMonitorRequest2Value) => onAiModeMonitorRequest2(
                aiModeMonitorRequest2Value),
            _ when TryGetAiModeMonitorRequest2WithOptionalCountry(
                out var aiModeMonitorRequest2WithOptionalCountryValue) => onAiModeMonitorRequest2WithOptionalCountry(
                aiModeMonitorRequest2WithOptionalCountryValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AiModeMonitorRequest2AnyOf)} holds no value.")
        };

    public void Match(Action<AiModeMonitorRequest2> onAiModeMonitorRequest2,
        Action<AiModeMonitorRequest2WithOptionalCountry> onAiModeMonitorRequest2WithOptionalCountry,
        Action<JsonElement> otherwise)
    {
        if (TryGetAiModeMonitorRequest2(out var aiModeMonitorRequest2Value)) onAiModeMonitorRequest2(
            aiModeMonitorRequest2Value);
        else if (TryGetAiModeMonitorRequest2WithOptionalCountry(
            out var aiModeMonitorRequest2WithOptionalCountryValue)) onAiModeMonitorRequest2WithOptionalCountry(
            aiModeMonitorRequest2WithOptionalCountryValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AiModeMonitorRequest2AnyOf)} holds no value.");
    }

    public virtual bool Equals(AiModeMonitorRequest2AnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAiModeMonitorRequest2(out var value) => other.TryGetAiModeMonitorRequest2(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAiModeMonitorRequest2WithOptionalCountry(
                out var value) => other.TryGetAiModeMonitorRequest2WithOptionalCountry(out var otherValue)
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

        if (TryGetAiModeMonitorRequest2(out var aiModeMonitorRequest2Value))
        {
            hash.Add(0);
            hash.AddValue(aiModeMonitorRequest2Value);
        }
        else if (TryGetAiModeMonitorRequest2WithOptionalCountry(out var aiModeMonitorRequest2WithOptionalCountryValue))
        {
            hash.Add(1);
            hash.AddValue(aiModeMonitorRequest2WithOptionalCountryValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AiModeMonitorRequest2AnyOfConverter : JsonConverter<AiModeMonitorRequest2AnyOf>
{
    public override AiModeMonitorRequest2AnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequest2>(root, options, out var aiModeMonitorRequest2Value))
        {
            return AiModeMonitorRequest2AnyOf.AiModeMonitorRequest2(aiModeMonitorRequest2Value);
        }
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequest2WithOptionalCountry>(
            root,
            options,
            out var aiModeMonitorRequest2WithOptionalCountryValue))
        {
            return AiModeMonitorRequest2AnyOf.AiModeMonitorRequest2WithOptionalCountry(
                aiModeMonitorRequest2WithOptionalCountryValue);
        }
        return AiModeMonitorRequest2AnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AiModeMonitorRequest2AnyOf value, JsonSerializerOptions options)
    {
        if (value.TryGetAiModeMonitorRequest2(out var aiModeMonitorRequest2Value))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequest2Value, options);
        }
        else if (value.TryGetAiModeMonitorRequest2WithOptionalCountry(
            out var aiModeMonitorRequest2WithOptionalCountryValue))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequest2WithOptionalCountryValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AiModeMonitorRequest2AnyOf)} contains no valid value to serialize.");
        }
    }
}
