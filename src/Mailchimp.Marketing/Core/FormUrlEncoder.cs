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
/// Encodes an object into a form URL-encoded content.
/// </summary>
public static class FormUrlEncoder
{
    /// <summary>
    /// Encodes an object into a form URL-encoded content using Deep Object notation.
    /// </summary>
    /// <param name="value">Object to form URL-encode. You can pass in an object or dictionary, but not lists, strings, or primitives.</param>
    /// <exception cref="Exception">Throws when passing in a list, a string, or a primitive value.</exception>
    internal static FormUrlEncodedContent EncodeAsDeepObject(object value) =>
        new(QueryStringConverter.ToDeepObject(value));

    /// <summary>
    /// Encodes an object into a form URL-encoded content using Exploded Form notation.
    /// </summary>
    /// <param name="value">Object to form URL-encode. You can pass in an object or dictionary, but not lists, strings, or primitives.</param>
    /// <exception cref="Exception">Throws when passing in a list, a string, or a primitive value.</exception>
    internal static FormUrlEncodedContent EncodeAsExplodedForm(object value) =>
        new(QueryStringConverter.ToExplodedForm(value));

    /// <summary>
    /// Encodes an object into a form URL-encoded content using Form notation without exploding parameters.
    /// </summary>
    /// <param name="value">Object to form URL-encode. You can pass in an object or dictionary, but not lists, strings, or primitives.</param>
    /// <exception cref="Exception">Throws when passing in a list, a string, or a primitive value.</exception>
    internal static FormUrlEncodedContent EncodeAsForm(object value) =>
        new(QueryStringConverter.ToForm(value));
}
