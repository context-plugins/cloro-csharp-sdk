<!-- Generated file — do not edit; regenerated with the SDK. -->

# CreditsApi — operations

Accessor: `client.CreditsApi` · Source: `src/CloroDev/Api/CreditsApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCredits

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCredits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreditsResponse`
- **Error**: `ApiException<GetCreditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [401] · `TryGetRateLimitError1([NotNullWhen(true)] out RateLimitError1? value)` [429] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreditsResponse` | `src/CloroDev/Models/CreditsResponse.cs` |
| `GetCreditsError` | `src/CloroDev/Errors/GetCreditsError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `RateLimitError1` | `src/CloroDev/Models/RateLimitError1.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

