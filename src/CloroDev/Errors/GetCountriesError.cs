using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CloroDev.Core.ErrorResponse;
using CloroDev.Core.Models;
using CloroDev.Models;

namespace CloroDev.Errors;

public sealed class GetCountriesError : ApiError
{
    private readonly Optional<AuthenticationError> _authenticationErrorValue;

    private readonly Optional<ForbiddenError> _forbiddenErrorValue;

    private readonly Optional<IdempotencyConflictError> _idempotencyConflictErrorValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<NotFoundError> _notFoundErrorValue;

    private GetCountriesError(Optional<AuthenticationError> authenticationErrorValue,
        Optional<ForbiddenError> forbiddenErrorValue,
        Optional<IdempotencyConflictError> idempotencyConflictErrorValue,
        Optional<InternalError> internalErrorValue,
        Optional<NotFoundError> notFoundErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authenticationErrorValue = authenticationErrorValue;
        _forbiddenErrorValue = forbiddenErrorValue;
        _idempotencyConflictErrorValue = idempotencyConflictErrorValue;
        _internalErrorValue = internalErrorValue;
        _notFoundErrorValue = notFoundErrorValue;
    }

    private static GetCountriesError AsAuthenticationError(AuthenticationError value) =>
        new(Optional<AuthenticationError>.Some(value), default, default, default, default, default);

    private static GetCountriesError AsForbiddenError(ForbiddenError value) =>
        new(default, Optional<ForbiddenError>.Some(value), default, default, default, default);

    private static GetCountriesError AsIdempotencyConflictError(IdempotencyConflictError value) =>
        new(default, default, Optional<IdempotencyConflictError>.Some(value), default, default, default);

    private static GetCountriesError AsInternalError(InternalError value) =>
        new(default, default, default, Optional<InternalError>.Some(value), default, default);

    private static GetCountriesError AsNotFoundError(NotFoundError value) =>
        new(default, default, default, default, Optional<NotFoundError>.Some(value), default);

    private static GetCountriesError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value) =>
        _authenticationErrorValue.TryGetValue(out value);

    public bool TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value) =>
        _forbiddenErrorValue.TryGetValue(out value);

    public bool TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value) =>
        _idempotencyConflictErrorValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value) =>
        _notFoundErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthenticationError, TResult> onAuthenticationError,
        Func<ForbiddenError, TResult> onForbiddenError,
        Func<IdempotencyConflictError, TResult> onIdempotencyConflictError,
        Func<InternalError, TResult> onInternalError,
        Func<NotFoundError, TResult> onNotFoundError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthenticationError(out var authenticationErrorValue) => onAuthenticationError(
                authenticationErrorValue),
            _ when TryGetForbiddenError(out var forbiddenErrorValue) => onForbiddenError(forbiddenErrorValue),
            _ when TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue) => onIdempotencyConflictError(
                idempotencyConflictErrorValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetNotFoundError(out var notFoundErrorValue) => onNotFoundError(notFoundErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCountriesError)} holds no value.")
        };

    public void Match(Action<AuthenticationError> onAuthenticationError,
        Action<ForbiddenError> onForbiddenError,
        Action<IdempotencyConflictError> onIdempotencyConflictError,
        Action<InternalError> onInternalError,
        Action<NotFoundError> onNotFoundError,
        Action<RawError> otherwise)
    {
        if (TryGetAuthenticationError(out var authenticationErrorValue)) onAuthenticationError(
            authenticationErrorValue);
        else if (TryGetForbiddenError(out var forbiddenErrorValue)) onForbiddenError(forbiddenErrorValue);
        else if (TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue)) onIdempotencyConflictError(
            idempotencyConflictErrorValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetNotFoundError(out var notFoundErrorValue)) onNotFoundError(notFoundErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCountriesError)} holds no value.");
    }

    private static Task<GetCountriesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AuthenticationError>().As(AsAuthenticationError),
            401 => response.Json<InternalError>().As(AsInternalError),
            404 => response.Json<NotFoundError>().As(AsNotFoundError),
            429 => response.Json<ForbiddenError>().As(AsForbiddenError),
            500 => response.Json<IdempotencyConflictError>().As(AsIdempotencyConflictError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCountriesError> Response { get; } = new(Create);
}
