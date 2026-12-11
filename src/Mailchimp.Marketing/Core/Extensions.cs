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

using global::System.Diagnostics.CodeAnalysis;
using global::System.Runtime.Serialization;

namespace Mailchimp.Marketing.Core;

internal static class Extensions
{
    public static string Stringify(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field is not null)
        {
            var attribute = (EnumMemberAttribute?)
                global::System.Attribute.GetCustomAttribute(field, typeof(EnumMemberAttribute));
            return attribute?.Value ?? value.ToString();
        }
        return value.ToString();
    }

    /// <summary>
    /// Asserts that a condition is true, throwing an exception with the specified message if it is false.
    /// </summary>
    /// <param name="value">The object the extension method is invoked on; unused.</param>
    /// <param name="condition">The condition to assert.</param>
    /// <param name="message">The exception message if the assertion fails.</param>
    /// <exception cref="Exception">Thrown when the condition is false.</exception>
    internal static void Assert(this object value, bool condition, string message)
    {
        if (!condition)
        {
            throw new global::System.Exception(message);
        }
    }

    /// <summary>
    /// Asserts that a value is not null, throwing an exception with the specified message if it is null.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to assert.</typeparam>
    /// <param name="_unused">The object the extension method is invoked on; unused.</param>
    /// <param name="value">The value to assert is not null.</param>
    /// <param name="message">The exception message if the assertion fails.</param>
    /// <returns>The non-null value.</returns>
    /// <exception cref="Exception">Thrown when the value is null.</exception>
    internal static TValue Assert<TValue>(
        this object _unused,
        [NotNull] TValue? value,
        string message
    )
        where TValue : class
    {
        if (value is null)
        {
            throw new global::System.Exception(message);
        }
        return value;
    }
}
