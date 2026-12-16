<!-- Generated file — do not edit; regenerated with the SDK. -->

# Credits — operations

Accessor: `client.Credits` · Source: `src/Cloro/Api/Credits.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCredits

- **Auth**: `options.BearerAuth`
- **Signature**: `GetCredits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreditsResponse`
- **Result**: `Task<ApiResult<CreditsResponse, GetCreditsError>> GetCreditsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCreditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAuthenticationErrorCloroDevCreditsApi([NotNullWhen(true)] out AuthenticationErrorCloroDevCreditsApi? value)` [401] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreditsResponse` | `src/Cloro/Models/CreditsResponse.cs` |
| `GetCreditsError` | `src/Cloro/Errors/GetCreditsError.cs` |
| `AuthenticationErrorCloroDevCreditsApi` | `src/Cloro/Models/AuthenticationErrorCloroDevCreditsApi.cs` |
| `RateLimitError` | `src/Cloro/Models/RateLimitError.cs` |
| `InternalError` | `src/Cloro/Models/InternalError.cs` |

