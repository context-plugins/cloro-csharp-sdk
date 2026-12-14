using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

/// <summary>
/// ChatGPT's response data. An array, with one response for each prompt in order, when <c>prompt</c> is an array.
/// </summary>
[JsonConverter(typeof(ResultChatGptMonitorResponse2Converter))]
public record ResultChatGptMonitorResponse2
{
    private readonly Optional<ChatGptResult> _chatGptResultValue;

    private readonly Optional<IReadOnlyList<ChatGptResult>> _listOfChatGptResultValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ResultChatGptMonitorResponse2(Optional<ChatGptResult> chatGptResultValue,
        Optional<IReadOnlyList<ChatGptResult>> listOfChatGptResultValue,
        Optional<UnknownArm> unknownValue)
    {
        _chatGptResultValue = chatGptResultValue;
        _listOfChatGptResultValue = listOfChatGptResultValue;
        _unknownValue = unknownValue;
    }

    public static ResultChatGptMonitorResponse2 ChatGptResult(ChatGptResult value) =>
        new(Optional<ChatGptResult>.Some(value), default, default);

    public static ResultChatGptMonitorResponse2 ListOfChatGptResult(IReadOnlyList<ChatGptResult> value) =>
        new(default, Optional<IReadOnlyList<ChatGptResult>>.Some(value), default);

    internal static ResultChatGptMonitorResponse2 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetChatGptResult([NotNullWhen(true)] out ChatGptResult? value) =>
        _chatGptResultValue.TryGetValue(out value);

    public bool TryGetListOfChatGptResult([NotNullWhen(true)] out IReadOnlyList<ChatGptResult>? value) =>
        _listOfChatGptResultValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ResultChatGptMonitorResponse2(ChatGptResult value) => ChatGptResult(value);

    public TResult Match<TResult>(Func<ChatGptResult, TResult> onChatGptResult,
        Func<IReadOnlyList<ChatGptResult>, TResult> onListOfChatGptResult,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetChatGptResult(out var chatGptResultValue) => onChatGptResult(chatGptResultValue),
            _ when TryGetListOfChatGptResult(out var listOfChatGptResultValue) => onListOfChatGptResult(
                listOfChatGptResultValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ResultChatGptMonitorResponse2)} holds no value.")
        };

    public void Match(Action<ChatGptResult> onChatGptResult,
        Action<IReadOnlyList<ChatGptResult>> onListOfChatGptResult,
        Action<JsonElement> otherwise)
    {
        if (TryGetChatGptResult(out var chatGptResultValue)) onChatGptResult(chatGptResultValue);
        else if (TryGetListOfChatGptResult(out var listOfChatGptResultValue)) onListOfChatGptResult(
            listOfChatGptResultValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ResultChatGptMonitorResponse2)} holds no value.");
    }

    public virtual bool Equals(ResultChatGptMonitorResponse2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetChatGptResult(out var value) => other.TryGetChatGptResult(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetListOfChatGptResult(out var value) => other.TryGetListOfChatGptResult(out var otherValue)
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

        if (TryGetChatGptResult(out var chatGptResultValue))
        {
            hash.Add(0);
            hash.AddValue(chatGptResultValue);
        }
        else if (TryGetListOfChatGptResult(out var listOfChatGptResultValue))
        {
            hash.Add(1);
            hash.AddValue(listOfChatGptResultValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ResultChatGptMonitorResponse2Converter : JsonConverter<ResultChatGptMonitorResponse2>
{
    public override ResultChatGptMonitorResponse2 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ChatGptResult>(root, options, out var chatGptResultValue))
        {
            return ResultChatGptMonitorResponse2.ChatGptResult(chatGptResultValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ChatGptResult>>(
            root,
            options,
            out var listOfChatGptResultValue))
        {
            return ResultChatGptMonitorResponse2.ListOfChatGptResult(listOfChatGptResultValue);
        }
        return ResultChatGptMonitorResponse2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ResultChatGptMonitorResponse2 value,
        JsonSerializerOptions options)
    {
        if (value.TryGetChatGptResult(out var chatGptResultValue))
        {
            JsonSerializer.Serialize(writer, chatGptResultValue, options);
        }
        else if (value.TryGetListOfChatGptResult(out var listOfChatGptResultValue))
        {
            JsonSerializer.Serialize(writer, listOfChatGptResultValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ResultChatGptMonitorResponse2)} contains no valid value to serialize.");
        }
    }
}
