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

#if !NET5_0_OR_GREATER
namespace Mailchimp.Marketing.Core;

/// <summary>
/// Polyfill extension providing a <c>ReadAsStringAsync(CancellationToken)</c> overload
/// for target frameworks older than .NET 5, where only the parameterless
/// <c>ReadAsStringAsync()</c> is available.
/// </summary>
internal static class HttpContentExtensions
{
    internal static Task<string> ReadAsStringAsync(
        this HttpContent httpContent,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        return httpContent.ReadAsStringAsync();
    }
}
#endif
