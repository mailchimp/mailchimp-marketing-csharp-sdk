// Copyright © 2026 Intuit Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SPDX-License-Identifier: Apache-2.0

using global::System.Net.Http;
using global::System.Net.Http.Headers;
using global::System.Text;

namespace Mailchimp.Marketing.Core;

internal abstract record BaseRequest
{
    internal string? BaseUrl { get; init; }

    internal required HttpMethod Method { get; init; }

    internal required string Path { get; init; }

    internal string? ContentType { get; init; }

    /// <summary>
    /// The query string for this request (including the leading '?' if non-empty).
    /// </summary>
    internal string? QueryString { get; init; }

    internal Dictionary<string, string> Headers { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);

    internal IRequestOptions? Options { get; init; }

    internal abstract HttpContent? CreateContent();

    protected static (
        Encoding encoding,
        string? charset,
        string mediaType
    ) ParseContentTypeOrDefault(
        string? contentType,
        Encoding encodingFallback,
        string mediaTypeFallback
    )
    {
        var encoding = encodingFallback;
        var mediaType = mediaTypeFallback;
        string? charset = null;
        if (string.IsNullOrEmpty(contentType))
        {
            return (encoding, charset, mediaType);
        }

        if (!MediaTypeHeaderValue.TryParse(contentType, out var mediaTypeHeaderValue))
        {
            return (encoding, charset, mediaType);
        }

        if (!string.IsNullOrEmpty(mediaTypeHeaderValue.CharSet))
        {
            charset = mediaTypeHeaderValue.CharSet;
            encoding = Encoding.GetEncoding(mediaTypeHeaderValue.CharSet);
        }

        if (!string.IsNullOrEmpty(mediaTypeHeaderValue.MediaType))
        {
            mediaType = mediaTypeHeaderValue.MediaType;
        }

        return (encoding, charset, mediaType);
    }

    protected static Encoding Utf8NoBom => EncodingCache.Utf8NoBom;
}
