using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CloroDev.Core;
using CloroDev.Core.Exceptions;
using CloroDev.Core.Models;
using CloroDev.Core.Request;
using CloroDev.Core.Response;
using CloroDev.Errors;
using CloroDev.Models;
using CloroDev.Requests.MonitorApi;

namespace CloroDev.Api;

public sealed class MonitorApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MonitorApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getGoogleProduct
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GoogleProductResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGoogleProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the product panel that a Google Search or Google AI Mode product opens: merchant offers, description, specifications, reviews, images and related products. Send the <c>productResultToken</c> from a Google Search <c>result.shoppingCards</c> card or <c>result.aioverview.inlineProducts</c> entry, or from a Google AI Mode <c>result.shoppingCards</c> or <c>result.inlineProducts</c> entry.
    /// <para>
    /// Costs 1 credit, plus the 2-credit sync surcharge, and only when the request succeeds. A token expires five minutes after the scrape that issued it. If you send the request async, set a high <c>priority</c>, so that the token does not expire in the queue.
    /// </para>
    /// </remarks>
    public Task<GoogleProductResponse> GetGoogleProduct(GetGoogleProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/google/product"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GoogleProductResponse>(),
            GetGoogleProductError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorAiMode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AiModeMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorAiModeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract structured data from AI Mode about your brand, products, or any topic across various regions
    /// </remarks>
    public Task<AiModeMonitorResponse> MonitorAiMode(MonitorAiModeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/aimode"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AiModeMonitorResponse>(),
            MonitorAiModeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorBing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BingMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorBingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract the organic results, the ads and the AI Overview (Bing's AI summary) from a Bing results page (bing.com/search), in the country you select. This is not Bing AI Mode: for the AI answer page at bing.com/copilotsearch, use <c>POST /v1/monitor/bing/aimode</c>.
    /// </remarks>
    public Task<BingMonitorResponse> MonitorBing(MonitorBingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/bing"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BingMonitorResponse>(),
            MonitorBingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorBingAiMode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BingAiModeMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorBingAiModeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract the answer, sources, citation pills, places and ads from Bing AI Mode (bing.com/copilotsearch) for a prompt, in the country you select.
    /// </remarks>
    public Task<BingAiModeMonitorResponse> MonitorBingAiMode(MonitorBingAiModeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/bing/aimode"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BingAiModeMonitorResponse>(),
            MonitorBingAiModeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorChatgpt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ChatGptMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorChatgptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract structured data from ChatGPT — answer text, cited sources, shopping cards, brand entities, and ads — for any prompt across supported regions
    /// </remarks>
    public Task<ChatGptMonitorResponse> MonitorChatgpt(MonitorChatgptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/chatgpt"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ChatGptMonitorResponse>(),
            MonitorChatgptError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorGemini
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GeminiMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorGeminiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract structured data from Google Gemini — generated answer text and cited sources for any prompt, with Markdown and HTML export formats
    /// </remarks>
    public Task<GeminiMonitorResponse> MonitorGemini(MonitorGeminiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/gemini"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GeminiMonitorResponse>(),
            MonitorGeminiError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorGoogle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GoogleMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorGoogleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract structured data from Google Search including organic results, People Also Ask, related searches, and optional AI Overview
    /// </remarks>
    public Task<GoogleMonitorResponse> MonitorGoogle(MonitorGoogleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/google"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GoogleMonitorResponse>(),
            MonitorGoogleError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorGoogleNews
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GoogleNewsMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorGoogleNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract structured news articles from Google News including titles, links, snippets, sources, dates, and thumbnails
    /// </remarks>
    public Task<GoogleNewsMonitorResponse> MonitorGoogleNews(MonitorGoogleNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/google/news"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GoogleNewsMonitorResponse>(),
            MonitorGoogleNewsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// monitorMetaAi
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MetaAiMonitorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MonitorMetaAiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Extract the answer, sources and citation pills from Meta AI (meta.ai, logged out) for a prompt, in the country you select.
    /// </remarks>
    public Task<MetaAiMonitorResponse> MonitorMetaAi(MonitorMetaAiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/meta-ai"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MetaAiMonitorResponse>(),
            MonitorMetaAiError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// resolveGoogleGoto
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResolveGoogleGotoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resolve one Google redirect link to its destination URL. Send the <c>redirectLink</c> that ships beside a link on a <see href="/api-reference/endpoint/monitor-google">Google Search</see>, <see href="/api-reference/endpoint/monitor-google-news">Google News</see>, or <see href="/api-reference/endpoint/monitor-aimode">AI Mode</see> response, and the response gives you the URL it points to.
    /// <para>
    /// Costs 0 credits for paying customers (an active subscription or bought credits), with no sync surcharge. Each request resolves one link. If the link does not resolve, the call returns <c>502</c>, and you can retry it later.
    /// </para>
    /// </remarks>
    public Task<Webhook> ResolveGoogleGoto(ResolveGoogleGotoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/monitor/google/goto"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            ResolveGoogleGotoError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
