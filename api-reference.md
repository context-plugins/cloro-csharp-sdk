# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [CloroDevClient](src/CloroDev/CloroDevClient.cs)

## Async

> Source: [Async](src/CloroDev/Api/Async.cs)

<details>
<summary><code>Task&lt;ClearQueueResponse&gt; ClearAsyncQueue(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes every task still in the `QUEUED` state for the authenticated organization, letting you drain a pending backlog in one call instead of opening a support request. Tasks that are already `PROCESSING` are in-flight on a worker and are left untouched, as are `COMPLETED` and `FAILED` tasks. Queued tasks have not been charged, so clearing them does not affect your credit balance. The call is safe to repeat — if the queue is already empty it simply returns `cleared: 0`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Async.ClearAsyncQueue();
    // TODO: Handle 'response' of type ClearQueueResponse
}
catch (ApiException<ClearAsyncQueueError> ex)
{
    if (ex.Error.TryGetAuthenticationError(out var error))
    {
        // TODO: Handle 'error' of type AuthenticationError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClearQueueResponse](src/CloroDev/Models/ClearQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[ClearAsyncQueueError](src/CloroDev/Errors/ClearAsyncQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AsyncTaskCreateResponse&gt; CreateAsyncTask(CreateAsyncTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submit an asynchronous task for background processing. Returns a task ID that you can use to poll for results or receive via webhook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Async.CreateAsyncTask(new CreateAsyncTaskRequest
    {
        Body = new BatchTaskRequest
        {
            TaskType = TaskType.Chatgpt,
            Payload = new Dictionary<string, JsonElement>(),
            Priority = 5,
            IdempotencyKey = "your-custom-identifier-123",
            Webhook = new WebhookBatchTaskRequest { Url = "https://your-app.com/webhook-handler" },
        },
    });
    // TODO: Handle 'response' of type AsyncTaskCreateResponse
}
catch (ApiException<CreateAsyncTaskError> ex)
{
    if (ex.Error.TryGetValidationError(out var error))
    {
        // TODO: Handle 'error' of type ValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAsyncTaskRequest](src/CloroDev/Requests/Async/CreateAsyncTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AsyncTaskCreateResponse](src/CloroDev/Models/AsyncTaskCreateResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[CreateAsyncTaskError](src/CloroDev/Errors/CreateAsyncTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchTaskResponse&gt; CreateBatchAsyncTasks(CreateBatchAsyncTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submit up to 500 async tasks in one request. Each task is validated independently, so one invalid task does not block the rest. Returns per-task results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Async.CreateBatchAsyncTasks(new CreateBatchAsyncTasksRequest
    {
        Body = [
            new BatchTaskRequest
            {
                TaskType = TaskType.Chatgpt,
                Payload = new Dictionary<string, JsonElement>(),
                Priority = 5,
                IdempotencyKey = "batch-chatgpt-001",
                Webhook = new WebhookBatchTaskRequest { Url = "https://your-app.com/webhook-handler" },
            },
            new BatchTaskRequest
            {
                TaskType = TaskType.Aimode,
                Payload = new Dictionary<string, JsonElement>(),
                Priority = 3,
                IdempotencyKey = "batch-aimode-001",
            },
        ],
    });
    // TODO: Handle 'response' of type BatchTaskResponse
}
catch (ApiException<CreateBatchAsyncTasksError> ex)
{
    if (ex.Error.TryGetValidationError(out var error))
    {
        // TODO: Handle 'error' of type ValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBatchAsyncTasksRequest](src/CloroDev/Requests/Async/CreateBatchAsyncTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchTaskResponse](src/CloroDev/Models/BatchTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[CreateBatchAsyncTasksError](src/CloroDev/Errors/CreateBatchAsyncTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AsyncStatusResponse&gt; GetAsyncStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get organization-wide async queue metrics including queued and processing task counts, and concurrency usage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Async.GetAsyncStatus();
    // TODO: Handle 'response' of type AsyncStatusResponse
}
catch (ApiException<GetAsyncStatusError> ex)
{
    if (ex.Error.TryGetAuthenticationError(out var error))
    {
        // TODO: Handle 'error' of type AuthenticationError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AsyncStatusResponse](src/CloroDev/Models/AsyncStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetAsyncStatusError](src/CloroDev/Errors/GetAsyncStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TaskStatusResponse&gt; GetTaskStatus(GetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Poll the status and result of an asynchronous task by ID. Returns the task state and, once complete, the full structured result payload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Async.GetTaskStatus(new GetTaskStatusRequest
    {
        TaskId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type TaskStatusResponse
}
catch (ApiException<GetTaskStatusError> ex)
{
    if (ex.Error.TryGetAuthenticationError(out var error))
    {
        // TODO: Handle 'error' of type AuthenticationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskStatusRequest](src/CloroDev/Requests/Async/GetTaskStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaskStatusResponse](src/CloroDev/Models/TaskStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetTaskStatusError](src/CloroDev/Errors/GetTaskStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Countries

> Source: [Countries](src/CloroDev/Api/Countries.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;string&gt;&gt; GetCountries(GetCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all supported ISO 3166-1 alpha-2 country codes. Can be filtered by model to get countries available for specific AI providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Countries.GetCountries(new GetCountriesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
catch (ApiException<GetCountriesError> ex)
{
    if (ex.Error.TryGetAuthenticationError(out var error))
    {
        // TODO: Handle 'error' of type AuthenticationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCountriesRequest](src/CloroDev/Requests/Countries/GetCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetCountriesError](src/CloroDev/Errors/GetCountriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CreditsApi

> Source: [CreditsApi](src/CloroDev/Api/CreditsApi.cs)

<details>
<summary><code>Task&lt;CreditsResponse&gt; GetCredits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read your organization's current credit balance and billing cycle. Lets you observe your balance programmatically — including from async-only workloads — without making a sync /v1/monitor/* request just to inspect the X-Credits-Remaining header. The balance is cached and can lag by up to 60 seconds. Queued async tasks are re-checked against your live balance when the scheduler picks them up.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CreditsApi.GetCredits();
    // TODO: Handle 'response' of type CreditsResponse
}
catch (ApiException<GetCreditsError> ex)
{
    if (ex.Error.TryGetInternalError(out var error))
    {
        // TODO: Handle 'error' of type InternalError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreditsResponse](src/CloroDev/Models/CreditsResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetCreditsError](src/CloroDev/Errors/GetCreditsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MonitorApi

> Source: [MonitorApi](src/CloroDev/Api/MonitorApi.cs)

<details>
<summary><code>Task&lt;GoogleProductResponse&gt; GetGoogleProduct(GetGoogleProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the product panel that a Google Search or Google AI Mode product opens: merchant offers, description, specifications, reviews, images and related products. Send the `productResultToken` from a Google Search `result.shoppingCards` card or `result.aioverview.inlineProducts` entry, or from a Google AI Mode `result.shoppingCards` or `result.inlineProducts` entry.

Costs 1 credit, plus the 2-credit sync surcharge, and only when the request succeeds. A token expires five minutes after the scrape that issued it. If you send the request async, set a high `priority`, so that the token does not expire in the queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.GetGoogleProduct(new GetGoogleProductRequest
    {
        Body = new GoogleProductRequest { ProductResultToken = "some example string" },
    });
    // TODO: Handle 'response' of type GoogleProductResponse
}
catch (ApiException<GetGoogleProductError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGoogleProductRequest](src/CloroDev/Requests/MonitorApi/GetGoogleProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GoogleProductResponse](src/CloroDev/Models/GoogleProductResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetGoogleProductError](src/CloroDev/Errors/GetGoogleProductError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AiModeMonitorResponse&gt; MonitorAiMode(MonitorAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract structured data from AI Mode about your brand, products, or any topic across various regions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorAiMode(new MonitorAiModeRequest
    {
        Body = new V1MonitorAimodeRequest { Country = country, Gl = "some example string" },
    });
    // TODO: Handle 'response' of type AiModeMonitorResponse
}
catch (ApiException<MonitorAiModeError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorAiModeRequest](src/CloroDev/Requests/MonitorApi/MonitorAiModeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AiModeMonitorResponse](src/CloroDev/Models/AiModeMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorAiModeError](src/CloroDev/Errors/MonitorAiModeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BingMonitorResponse&gt; MonitorBing(MonitorBingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract the organic results, the ads and the AI Overview (Bing's AI summary) from a Bing results page (bing.com/search), in the country you select. This is not Bing AI Mode: for the AI answer page at bing.com/copilotsearch, use `POST /v1/monitor/bing/aimode`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorBing(new MonitorBingRequest
    {
        Body = new BingMonitorRequest
        {
            Query = "how to remove rust from cast iron",
            Country = CountryCode5.Us,
            Include = new IncludeBingMonitorRequest { Aioverview = true },
        },
    });
    // TODO: Handle 'response' of type BingMonitorResponse
}
catch (ApiException<MonitorBingError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorBingRequest](src/CloroDev/Requests/MonitorApi/MonitorBingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BingMonitorResponse](src/CloroDev/Models/BingMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorBingError](src/CloroDev/Errors/MonitorBingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BingAiModeMonitorResponse&gt; MonitorBingAiMode(MonitorBingAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract the answer, sources, citation pills, places and ads from Bing AI Mode (bing.com/copilotsearch) for a prompt, in the country you select.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorBingAiMode(new MonitorBingAiModeRequest
    {
        Body = new BingAiModeMonitorRequest { Prompt = "some example string", Country = CountryCode6.Ad },
    });
    // TODO: Handle 'response' of type BingAiModeMonitorResponse
}
catch (ApiException<MonitorBingAiModeError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorBingAiModeRequest](src/CloroDev/Requests/MonitorApi/MonitorBingAiModeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BingAiModeMonitorResponse](src/CloroDev/Models/BingAiModeMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorBingAiModeError](src/CloroDev/Errors/MonitorBingAiModeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ChatGptMonitorResponse&gt; MonitorChatgpt(MonitorChatgptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract structured data from ChatGPT — answer text, cited sources, shopping cards, brand entities, and ads — for any prompt across supported regions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorChatgpt(new MonitorChatgptRequest
    {
        Body = new ChatGptMonitorRequest { Prompt = "some example string", Country = CountryCode1.Ad },
    });
    // TODO: Handle 'response' of type ChatGptMonitorResponse
}
catch (ApiException<MonitorChatgptError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorChatgptRequest](src/CloroDev/Requests/MonitorApi/MonitorChatgptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ChatGptMonitorResponse](src/CloroDev/Models/ChatGptMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorChatgptError](src/CloroDev/Errors/MonitorChatgptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GeminiMonitorResponse&gt; MonitorGemini(MonitorGeminiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract structured data from Google Gemini — generated answer text and cited sources for any prompt, with Markdown and HTML export formats

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorGemini(new MonitorGeminiRequest
    {
        Body = new GeminiMonitorRequest { Prompt = "some example string", Country = CountryCode1.Ad },
    });
    // TODO: Handle 'response' of type GeminiMonitorResponse
}
catch (ApiException<MonitorGeminiError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorGeminiRequest](src/CloroDev/Requests/MonitorApi/MonitorGeminiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GeminiMonitorResponse](src/CloroDev/Models/GeminiMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorGeminiError](src/CloroDev/Errors/MonitorGeminiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GoogleMonitorResponse&gt; MonitorGoogle(MonitorGoogleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract structured data from Google Search including organic results, People Also Ask, related searches, and optional AI Overview

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorGoogle(new MonitorGoogleRequest
    {
        Body = new V1MonitorGoogleRequest
        {
            Query = "some example string",
            Url = "https://example.com",
            Country = country,
            Gl = "some example string",
        },
    });
    // TODO: Handle 'response' of type GoogleMonitorResponse
}
catch (ApiException<MonitorGoogleError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorGoogleRequest](src/CloroDev/Requests/MonitorApi/MonitorGoogleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GoogleMonitorResponse](src/CloroDev/Models/GoogleMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorGoogleError](src/CloroDev/Errors/MonitorGoogleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GoogleNewsMonitorResponse&gt; MonitorGoogleNews(MonitorGoogleNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract structured news articles from Google News including titles, links, snippets, sources, dates, and thumbnails

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorGoogleNews(new MonitorGoogleNewsRequest
    {
        Body = new V1MonitorGoogleNewsRequest { Country = country, Gl = "some example string" },
    });
    // TODO: Handle 'response' of type GoogleNewsMonitorResponse
}
catch (ApiException<MonitorGoogleNewsError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorGoogleNewsRequest](src/CloroDev/Requests/MonitorApi/MonitorGoogleNewsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GoogleNewsMonitorResponse](src/CloroDev/Models/GoogleNewsMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorGoogleNewsError](src/CloroDev/Errors/MonitorGoogleNewsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MetaAiMonitorResponse&gt; MonitorMetaAi(MonitorMetaAiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract the answer, sources and citation pills from Meta AI (meta.ai, logged out) for a prompt, in the country you select.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.MonitorMetaAi(new MonitorMetaAiRequest
    {
        Body = new MetaAiMonitorRequest { Prompt = "some example string", Country = CountryCode7.Ad },
    });
    // TODO: Handle 'response' of type MetaAiMonitorResponse
}
catch (ApiException<MonitorMetaAiError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MonitorMetaAiRequest](src/CloroDev/Requests/MonitorApi/MonitorMetaAiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MetaAiMonitorResponse](src/CloroDev/Models/MetaAiMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[MonitorMetaAiError](src/CloroDev/Errors/MonitorMetaAiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Webhook&gt; ResolveGoogleGoto(ResolveGoogleGotoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resolve one Google redirect link to its destination URL. Send the `redirectLink` that ships beside a link on a [Google Search](/api-reference/endpoint/monitor-google), [Google News](/api-reference/endpoint/monitor-google-news), or [AI Mode](/api-reference/endpoint/monitor-aimode) response, and the response gives you the URL it points to.

Costs 0 credits for paying customers (an active subscription or bought credits), with no sync surcharge. Each request resolves one link. If the link does not resolve, the call returns `502`, and you can retry it later.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MonitorApi.ResolveGoogleGoto(new ResolveGoogleGotoRequest
    {
        Body = new V1MonitorGoogleGotoRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<ResolveGoogleGotoError> ex)
{
    if (ex.Error.TryGetRateLimitError(out var error))
    {
        // TODO: Handle 'error' of type RateLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResolveGoogleGotoRequest](src/CloroDev/Requests/MonitorApi/ResolveGoogleGotoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/CloroDev/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[ResolveGoogleGotoError](src/CloroDev/Errors/ResolveGoogleGotoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StatesApi

> Source: [StatesApi](src/CloroDev/Api/StatesApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;V1StatesResponse&gt;&gt; GetStates(GetStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of US states supported for state-level geo-targeting. Only US is currently supported — other country values return an empty array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StatesApi.GetStates(new GetStatesRequest { Country = "US" });
    // TODO: Handle 'response' of type IReadOnlyList<V1StatesResponse>
}
catch (ApiException<GetStatesError> ex)
{
    if (ex.Error.TryGetValidationError(out var error))
    {
        // TODO: Handle 'error' of type ValidationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatesRequest](src/CloroDev/Requests/StatesApi/GetStatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[V1StatesResponse](src/CloroDev/Models/V1StatesResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/CloroDev/Core/Exceptions/ApiException.cs)&lt;[GetStatesError](src/CloroDev/Errors/GetStatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

