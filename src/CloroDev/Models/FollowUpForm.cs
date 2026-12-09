using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models;

/// <summary>
/// The form that ChatGPT shows at the end of an answer to refine the prompt: questions with options, and a button that sends a follow-up prompt. <c>null</c> when the answer has no form. The form is not part of <c>text</c> or <c>markdown</c>. Schema at /api-reference/endpoint/chatgpt/follow-up-form.
/// </summary>
public record FollowUpForm
{
    /// <summary>
    /// The questions, in the order ChatGPT shows them.
    /// </summary>
    [JsonPropertyName("questions")]
    public required IReadOnlyList<Question> Questions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The label of the button that sends the follow-up prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submitLabel")]
    public string? SubmitLabel { get; init; }

    /// <summary>
    /// The prompt that the button sends, with <c>{name}</c> where ChatGPT puts the answer to the question of that <c>name</c>. Absent when cloro cannot read it as a template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("followUpPrompt")]
    public string? FollowUpPrompt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FollowUpForm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Questions.ValueEquals(other.Questions)
            && SubmitLabel.ValueEquals(other.SubmitLabel)
            && FollowUpPrompt.ValueEquals(other.FollowUpPrompt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Questions);
        hash.AddValue(SubmitLabel);
        hash.AddValue(FollowUpPrompt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
