
#nullable enable

namespace LalalAI
{
    public partial class StemSeparationClient
    {


        private static readonly global::LalalAI.EndPointSecurityRequirement s_SplitSplitEnhancedSecurityRequirement0 =
            new global::LalalAI.EndPointSecurityRequirement
            {
                Authorizations = new global::LalalAI.EndPointAuthorizationRequirement[]
                {                    new global::LalalAI.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApikeyXLicenseKey",
                        Location = "Header",
                        Name = "X-License-Key",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };
        private static readonly global::LalalAI.EndPointSecurityRequirement[] s_SplitSplitEnhancedSecurityRequirements =
            new global::LalalAI.EndPointSecurityRequirement[]
            {                s_SplitSplitEnhancedSecurityRequirement0,
            };
        partial void PrepareSplitSplitEnhancedArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::LalalAI.StemSeparatorSplitParameters request);
        partial void PrepareSplitSplitEnhancedRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::LalalAI.StemSeparatorSplitParameters request);
        partial void ProcessSplitSplitEnhancedResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessSplitSplitEnhancedResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Split a file into stems using the stem separator presets<br/>
        /// Extracts one stem from a song. You get two files: the stem and the rest of the song without it.<br/>
        /// For speech recordings use `/split/voice_clean/` (noise in the background) or `/split/demuser/` (music in the background).<br/>
        /// **Stems**<br/>
        /// | Stem | What it extracts | `auto` currently picks | Accepted splitters |<br/>
        /// |---|---|---|---|<br/>
        /// | `vocals` | Singing: lead and backing vocals | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `drum` | Drums | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `bass` | Bass | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `piano` | Piano | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `guitar` | Any guitar, electric and acoustic together | andromeda | andromeda |<br/>
        /// | `electric_guitar` | Electric guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `acoustic_guitar` | Acoustic guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `synthesizer` | Synthesizers | phoenix | phoenix |<br/>
        /// | `strings` | String instruments | phoenix | phoenix |<br/>
        /// | `wind` | Wind instruments | phoenix | phoenix |<br/>
        /// A splitter not listed for the stem is rejected.<br/>
        /// `guitar` extracts all guitars into one track. To get only one kind of guitar, use `electric_guitar` or `acoustic_guitar`.<br/>
        /// Leave `splitter` as `auto` to get new models as soon as they are released, see [Stem Separation](#tag/stem-separation).<br/>
        /// **Result**<br/>
        /// `/check/` returns 2 tracks:<br/>
        /// ```<br/>
        /// {"type": "stem", "label": "&lt;stem&gt;", "url": "..."}<br/>
        /// {"type": "back", "label": "no_&lt;stem&gt;", "url": "..."}<br/>
        /// ```<br/>
        /// **Lead and backing vocals**<br/>
        /// For the `vocals` stem, set `multivocal: "lead_back"` to get lead and backing vocals as separate tracks.<br/>
        /// `/check/` then returns 4 tracks. The backing vocals track is left out if the song has none.<br/>
        /// - `vocals@0` (`stem`): lead vocals.<br/>
        /// - `vocals@1` (`stem`): backing vocals.<br/>
        /// - `no_vocals` (`back`): instrumental.<br/>
        /// - `mix_no_lead` (`back`): instrumental with backing vocals.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LalalAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LalalAI.Task> SplitSplitEnhancedAsync(

            global::LalalAI.StemSeparatorSplitParameters request,
            global::LalalAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await SplitSplitEnhancedAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Split a file into stems using the stem separator presets<br/>
        /// Extracts one stem from a song. You get two files: the stem and the rest of the song without it.<br/>
        /// For speech recordings use `/split/voice_clean/` (noise in the background) or `/split/demuser/` (music in the background).<br/>
        /// **Stems**<br/>
        /// | Stem | What it extracts | `auto` currently picks | Accepted splitters |<br/>
        /// |---|---|---|---|<br/>
        /// | `vocals` | Singing: lead and backing vocals | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `drum` | Drums | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `bass` | Bass | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `piano` | Piano | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `guitar` | Any guitar, electric and acoustic together | andromeda | andromeda |<br/>
        /// | `electric_guitar` | Electric guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `acoustic_guitar` | Acoustic guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `synthesizer` | Synthesizers | phoenix | phoenix |<br/>
        /// | `strings` | String instruments | phoenix | phoenix |<br/>
        /// | `wind` | Wind instruments | phoenix | phoenix |<br/>
        /// A splitter not listed for the stem is rejected.<br/>
        /// `guitar` extracts all guitars into one track. To get only one kind of guitar, use `electric_guitar` or `acoustic_guitar`.<br/>
        /// Leave `splitter` as `auto` to get new models as soon as they are released, see [Stem Separation](#tag/stem-separation).<br/>
        /// **Result**<br/>
        /// `/check/` returns 2 tracks:<br/>
        /// ```<br/>
        /// {"type": "stem", "label": "&lt;stem&gt;", "url": "..."}<br/>
        /// {"type": "back", "label": "no_&lt;stem&gt;", "url": "..."}<br/>
        /// ```<br/>
        /// **Lead and backing vocals**<br/>
        /// For the `vocals` stem, set `multivocal: "lead_back"` to get lead and backing vocals as separate tracks.<br/>
        /// `/check/` then returns 4 tracks. The backing vocals track is left out if the song has none.<br/>
        /// - `vocals@0` (`stem`): lead vocals.<br/>
        /// - `vocals@1` (`stem`): backing vocals.<br/>
        /// - `no_vocals` (`back`): instrumental.<br/>
        /// - `mix_no_lead` (`back`): instrumental with backing vocals.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LalalAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LalalAI.AutoSDKHttpResponse<global::LalalAI.Task>> SplitSplitEnhancedAsResponseAsync(

            global::LalalAI.StemSeparatorSplitParameters request,
            global::LalalAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareSplitSplitEnhancedArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::LalalAI.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SplitSplitEnhancedSecurityRequirements,
                operationName: "SplitSplitEnhancedAsync");

            using var __timeoutCancellationTokenSource = global::LalalAI.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::LalalAI.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::LalalAI.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::LalalAI.PathBuilder(
                                path: "/api/v1/split/stem_separator/",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::LalalAI.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::LalalAI.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSplitSplitEnhancedRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::LalalAI.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::LalalAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SplitSplitEnhanced",
                                methodName: "SplitSplitEnhancedAsync",
                                pathTemplate: "\"/api/v1/split/stem_separator/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::LalalAI.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::LalalAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::LalalAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LalalAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SplitSplitEnhanced",
                                methodName: "SplitSplitEnhancedAsync",
                                pathTemplate: "\"/api/v1/split/stem_separator/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LalalAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::LalalAI.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::LalalAI.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::LalalAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::LalalAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LalalAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SplitSplitEnhanced",
                                methodName: "SplitSplitEnhancedAsync",
                                pathTemplate: "\"/api/v1/split/stem_separator/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LalalAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessSplitSplitEnhancedResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::LalalAI.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::LalalAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SplitSplitEnhanced",
                                methodName: "SplitSplitEnhancedAsync",
                                pathTemplate: "\"/api/v1/split/stem_separator/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::LalalAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LalalAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SplitSplitEnhanced",
                                methodName: "SplitSplitEnhancedAsync",
                                pathTemplate: "\"/api/v1/split/stem_separator/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Bad Request
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::LalalAI.AnyOf<global::LalalAI.ApiV1ErrorResponse, global::LalalAI.CommonErrorResponse>? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::LalalAI.AnyOf<global::LalalAI.ApiV1ErrorResponse, global::LalalAI.CommonErrorResponse>.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::LalalAI.AnyOf<global::LalalAI.ApiV1ErrorResponse, global::LalalAI.CommonErrorResponse>.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::LalalAI.ApiException<global::LalalAI.AnyOf<global::LalalAI.ApiV1ErrorResponse, global::LalalAI.CommonErrorResponse>?>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Internal Server Error
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::LalalAI.InternalErrorResponse? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::LalalAI.InternalErrorResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::LalalAI.InternalErrorResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::LalalAI.ApiException<global::LalalAI.InternalErrorResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessSplitSplitEnhancedResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::LalalAI.Task.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::LalalAI.AutoSDKHttpResponse<global::LalalAI.Task>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LalalAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::LalalAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::LalalAI.Task.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::LalalAI.AutoSDKHttpResponse<global::LalalAI.Task>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LalalAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::LalalAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Split a file into stems using the stem separator presets<br/>
        /// Extracts one stem from a song. You get two files: the stem and the rest of the song without it.<br/>
        /// For speech recordings use `/split/voice_clean/` (noise in the background) or `/split/demuser/` (music in the background).<br/>
        /// **Stems**<br/>
        /// | Stem | What it extracts | `auto` currently picks | Accepted splitters |<br/>
        /// |---|---|---|---|<br/>
        /// | `vocals` | Singing: lead and backing vocals | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `drum` | Drums | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `bass` | Bass | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `piano` | Piano | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `guitar` | Any guitar, electric and acoustic together | andromeda | andromeda |<br/>
        /// | `electric_guitar` | Electric guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `acoustic_guitar` | Acoustic guitar only | andromeda | andromeda, perseus, orion, phoenix |<br/>
        /// | `synthesizer` | Synthesizers | phoenix | phoenix |<br/>
        /// | `strings` | String instruments | phoenix | phoenix |<br/>
        /// | `wind` | Wind instruments | phoenix | phoenix |<br/>
        /// A splitter not listed for the stem is rejected.<br/>
        /// `guitar` extracts all guitars into one track. To get only one kind of guitar, use `electric_guitar` or `acoustic_guitar`.<br/>
        /// Leave `splitter` as `auto` to get new models as soon as they are released, see [Stem Separation](#tag/stem-separation).<br/>
        /// **Result**<br/>
        /// `/check/` returns 2 tracks:<br/>
        /// ```<br/>
        /// {"type": "stem", "label": "&lt;stem&gt;", "url": "..."}<br/>
        /// {"type": "back", "label": "no_&lt;stem&gt;", "url": "..."}<br/>
        /// ```<br/>
        /// **Lead and backing vocals**<br/>
        /// For the `vocals` stem, set `multivocal: "lead_back"` to get lead and backing vocals as separate tracks.<br/>
        /// `/check/` then returns 4 tracks. The backing vocals track is left out if the song has none.<br/>
        /// - `vocals@0` (`stem`): lead vocals.<br/>
        /// - `vocals@1` (`stem`): backing vocals.<br/>
        /// - `no_vocals` (`back`): instrumental.<br/>
        /// - `mix_no_lead` (`back`): instrumental with backing vocals.
        /// </summary>
        /// <param name="sourceId">
        /// ID of the source file to be processed.<br/>
        /// Example: 2fe8f214-1771-4900-9e7e-570f823bd359
        /// </param>
        /// <param name="presets"></param>
        /// <param name="idempotencyKey">
        /// Unique uuid4 key to ensure idempotent requests.<br/>
        /// Prevents duplicate task execution with the same parameters.<br/>
        /// Can be reused until the task starts. Once processing begins, reusing this key will return an error.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::LalalAI.Task> SplitSplitEnhancedAsync(
            string sourceId,
            global::LalalAI.StemSeparatorSplitterPresetsV1 presets,
            string? idempotencyKey = default,
            global::LalalAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::LalalAI.StemSeparatorSplitParameters
            {
                SourceId = sourceId,
                Presets = presets,
                IdempotencyKey = idempotencyKey,
            };

            return await SplitSplitEnhancedAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}