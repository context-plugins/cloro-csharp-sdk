using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CloroDev.Core.ErrorResponse;
using CloroDev.Core.Models;
using CloroDev.Models;

namespace CloroDev.Errors;

public sealed class GetStatesError : ApiError
{
    private readonly Optional<AuthenticationError> _authenticationErrorValue;

    private readonly Optional<IdempotencyConflictError> _idempotencyConflictErrorValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<ValidationError> _validationErrorValue;

    private GetStatesError(Optional<AuthenticationError> authenticationErrorValue,
        Optional<IdempotencyConflictError> idempotencyConflictErrorValue,
        Optional<InternalError> internalErrorValue,
        Optional<ValidationError> validationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authenticationErrorValue = authenticationErrorValue;
        _idempotencyConflictErrorValue = idempotencyConflictErrorValue;
        _internalErrorValue = internalErrorValue;
        _validationErrorValue = validationErrorValue;
    }

    private static GetStatesError AsAuthenticationError(AuthenticationError value) =>
        new(Optional<AuthenticationError>.Some(value), default, default, default, default);

    private static GetStatesError AsIdempotencyConflictError(IdempotencyConflictError value) =>
        new(default, Optional<IdempotencyConflictError>.Some(value), default, default, default);

    private static GetStatesError AsInternalError(InternalError value) =>
        new(default, default, Optional<InternalError>.Some(value), default, default);

    private static GetStatesError AsValidationError(ValidationError value) =>
        new(default, default, default, Optional<ValidationError>.Some(value), default);

    private static GetStatesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value) =>
        _authenticationErrorValue.TryGetValue(out value);

    public bool TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value) =>
        _idempotencyConflictErrorValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetValidationError([NotNullWhen(true)] out ValidationError? value) =>
        _validationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthenticationError, TResult> onAuthenticationError,
        Func<IdempotencyConflictError, TResult> onIdempotencyConflictError,
        Func<InternalError, TResult> onInternalError,
        Func<ValidationError, TResult> onValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthenticationError(out var authenticationErrorValue) => onAuthenticationError(
                authenticationErrorValue),
            _ when TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue) => onIdempotencyConflictError(
                idempotencyConflictErrorValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetValidationError(out var validationErrorValue) => onValidationError(validationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetStatesError)} holds no value.")
        };

    public void Match(Action<AuthenticationError> onAuthenticationError,
        Action<IdempotencyConflictError> onIdempotencyConflictError,
        Action<InternalError> onInternalError,
        Action<ValidationError> onValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetAuthenticationError(out var authenticationErrorValue)) onAuthenticationError(
            authenticationErrorValue);
        else if (TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue)) onIdempotencyConflictError(
            idempotencyConflictErrorValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetValidationError(out var validationErrorValue)) onValidationError(validationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetStatesError)} holds no value.");
    }

    private static Task<GetStatesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationError>().As(AsValidationError),
            401 => response.Json<InternalError>().As(AsInternalError),
            429 => response.Json<AuthenticationError>().As(AsAuthenticationError),
            500 => response.Json<IdempotencyConflictError>().As(AsIdempotencyConflictError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetStatesError> Response { get; } = new(Create);
}
