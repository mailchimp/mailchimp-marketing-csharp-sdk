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

using global::System.Net;
using global::System.Net.Http;

namespace Mailchimp.Marketing.Core;

/// <summary>
/// Creates the default <see cref="HttpClient"/> used by the SDK, with automatic
/// response decompression enabled so that gzip/deflate encoded response bodies
/// are decompressed based on the response's Content-Encoding header.
/// </summary>
internal static class DefaultHttpClientFactory
{
    internal static HttpClient Create()
    {
        var handler = new HttpClientHandler
        {
#if NET5_0_OR_GREATER
            AutomaticDecompression = DecompressionMethods.All,
#else
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
#endif
        };
        return new HttpClient(handler);
    }
}
