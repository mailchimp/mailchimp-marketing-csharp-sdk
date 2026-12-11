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

namespace Mailchimp.Marketing.Core;

/// <summary>
/// Represents the headers sent with the request.
/// </summary>
internal sealed class Headers : Dictionary<string, HeaderValue>
{
    internal Headers() { }

    /// <summary>
    /// Initializes a new instance of the Headers class with the specified value.
    /// </summary>
    /// <param name="value"></param>
    internal Headers(Dictionary<string, string> value)
    {
        foreach (var kvp in value)
        {
            this[kvp.Key] = kvp.Value;
        }
    }

    /// <summary>
    /// Initializes a new instance of the Headers class with the specified value.
    /// </summary>
    /// <param name="value"></param>
    internal Headers(IEnumerable<KeyValuePair<string, HeaderValue>> value)
        : base(value.ToDictionary(e => e.Key, e => e.Value)) { }
}
