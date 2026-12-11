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

namespace Mailchimp.Marketing;

/// <summary>
/// Wraps a parsed response value with its raw HTTP response metadata.
/// </summary>
/// <typeparam name="T">The type of the parsed response data.</typeparam>
public readonly struct WithRawResponse<T>
{
    /// <summary>
    /// The parsed response data.
    /// </summary>
    public required T Data { get; init; }

    /// <summary>
    /// The raw HTTP response metadata.
    /// </summary>
    public required RawResponse RawResponse { get; init; }
}
