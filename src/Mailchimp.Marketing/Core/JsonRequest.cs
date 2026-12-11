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

namespace Mailchimp.Marketing.Core;

/// <summary>
/// The request object to be sent for JSON APIs.
/// </summary>
internal record JsonRequest : BaseRequest
{
    internal object? Body { get; init; }

    internal override HttpContent? CreateContent()
    {
        if (Body is null && Options?.AdditionalBodyProperties is null)
        {
            return null;
        }

        var (encoding, charset, mediaType) = ParseContentTypeOrDefault(
            ContentType,
            Utf8NoBom,
            "application/json"
        );
        var content = new StringContent(
            JsonUtils.SerializeWithAdditionalProperties(Body, Options?.AdditionalBodyProperties),
            encoding,
            mediaType
        );
        if (string.IsNullOrEmpty(charset) && content.Headers.ContentType is not null)
        {
            content.Headers.ContentType.CharSet = "";
        }

        return content;
    }
}
