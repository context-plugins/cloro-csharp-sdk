using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models.AnyOf;

[JsonConverter(typeof(GoogleNewsMonitorRequest2Converter))]
public record GoogleNewsMonitorRequest2
{
    private readonly Optional<GoogleNewsMonitorRequest3> _googleNewsMonitorRequest3Value;

    private readonly Optional<GoogleNewsMonitorRequest1> _googleNewsMonitorRequest1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private GoogleNewsMonitorRequest2(Optional<GoogleNewsMonitorRequest3> googleNewsMonitorRequest3Value,
        Optional<GoogleNewsMonitorRequest1> googleNewsMonitorRequest1Value,
        Optional<UnknownArm> unknownValue)
    {
        _googleNewsMonitorRequest3Value = googleNewsMonitorRequest3Value;
        _googleNewsMonitorRequest1Value = googleNewsMonitorRequest1Value;
        _unknownValue = unknownValue;
    }

    public static GoogleNewsMonitorRequest2 GoogleNewsMonitorRequest3(GoogleNewsMonitorRequest3 value) =>
        new(Optional<GoogleNewsMonitorRequest3>.Some(value), default, default);

    public static GoogleNewsMonitorRequest2 GoogleNewsMonitorRequest1(GoogleNewsMonitorRequest1 value) =>
        new(default, Optional<GoogleNewsMonitorRequest1>.Some(value), default);

    internal static GoogleNewsMonitorRequest2 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetGoogleNewsMonitorRequest3([NotNullWhen(true)] out GoogleNewsMonitorRequest3? value) =>
        _googleNewsMonitorRequest3Value.TryGetValue(out value);

    public bool TryGetGoogleNewsMonitorRequest1([NotNullWhen(true)] out GoogleNewsMonitorRequest1? value) =>
        _googleNewsMonitorRequest1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator GoogleNewsMonitorRequest2(GoogleNewsMonitorRequest3 value) =>
        GoogleNewsMonitorRequest3(value);

    public static implicit operator GoogleNewsMonitorRequest2(GoogleNewsMonitorRequest1 value) =>
        GoogleNewsMonitorRequest1(value);

    public TResult Match<TResult>(Func<GoogleNewsMonitorRequest3, TResult> onGoogleNewsMonitorRequest3,
        Func<GoogleNewsMonitorRequest1, TResult> onGoogleNewsMonitorRequest1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGoogleNewsMonitorRequest3(
                out var googleNewsMonitorRequest3Value) => onGoogleNewsMonitorRequest3(googleNewsMonitorRequest3Value),
            _ when TryGetGoogleNewsMonitorRequest1(
                out var googleNewsMonitorRequest1Value) => onGoogleNewsMonitorRequest1(googleNewsMonitorRequest1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(GoogleNewsMonitorRequest2)} holds no value.")
        };

    public void Match(Action<GoogleNewsMonitorRequest3> onGoogleNewsMonitorRequest3,
        Action<GoogleNewsMonitorRequest1> onGoogleNewsMonitorRequest1,
        Action<JsonElement> otherwise)
    {
        if (TryGetGoogleNewsMonitorRequest3(out var googleNewsMonitorRequest3Value)) onGoogleNewsMonitorRequest3(
            googleNewsMonitorRequest3Value);
        else if (TryGetGoogleNewsMonitorRequest1(out var googleNewsMonitorRequest1Value)) onGoogleNewsMonitorRequest1(
            googleNewsMonitorRequest1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(GoogleNewsMonitorRequest2)} holds no value.");
    }

    public virtual bool Equals(GoogleNewsMonitorRequest2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetGoogleNewsMonitorRequest3(out var value) => other.TryGetGoogleNewsMonitorRequest3(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetGoogleNewsMonitorRequest1(out var value) => other.TryGetGoogleNewsMonitorRequest1(
                    out var otherValue)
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

        if (TryGetGoogleNewsMonitorRequest3(out var googleNewsMonitorRequest3Value))
        {
            hash.Add(0);
            hash.AddValue(googleNewsMonitorRequest3Value);
        }
        else if (TryGetGoogleNewsMonitorRequest1(out var googleNewsMonitorRequest1Value))
        {
            hash.Add(1);
            hash.AddValue(googleNewsMonitorRequest1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class GoogleNewsMonitorRequest2Converter : JsonConverter<GoogleNewsMonitorRequest2>
{
    public override GoogleNewsMonitorRequest2 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<GoogleNewsMonitorRequest3>(
            root,
            options,
            out var googleNewsMonitorRequest3Value))
        {
            return GoogleNewsMonitorRequest2.GoogleNewsMonitorRequest3(googleNewsMonitorRequest3Value);
        }
        if (JsonSerializer.TryDeserialize<GoogleNewsMonitorRequest1>(
            root,
            options,
            out var googleNewsMonitorRequest1Value))
        {
            return GoogleNewsMonitorRequest2.GoogleNewsMonitorRequest1(googleNewsMonitorRequest1Value);
        }
        return GoogleNewsMonitorRequest2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, GoogleNewsMonitorRequest2 value, JsonSerializerOptions options)
    {
        if (value.TryGetGoogleNewsMonitorRequest3(out var googleNewsMonitorRequest3Value))
        {
            JsonSerializer.Serialize(writer, googleNewsMonitorRequest3Value, options);
        }
        else if (value.TryGetGoogleNewsMonitorRequest1(out var googleNewsMonitorRequest1Value))
        {
            JsonSerializer.Serialize(writer, googleNewsMonitorRequest1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(GoogleNewsMonitorRequest2)} contains no valid value to serialize.");
        }
    }
}
