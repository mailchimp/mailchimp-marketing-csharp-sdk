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

using NUnit.Framework.Constraints;

namespace NUnit.Framework;

/// <summary>
/// Extensions for NUnit constraints.
/// </summary>
public static class ReadOnlyMemoryComparerExtensions
{
    /// <summary>
    /// Extension method for comparing ReadOnlyMemory&lt;T&gt; in NUnit tests.
    /// </summary>
    /// <typeparam name="T">The type of elements in the ReadOnlyMemory.</typeparam>
    /// <param name="constraint">The Is.EqualTo() constraint instance.</param>
    /// <returns>A constraint that can compare ReadOnlyMemory&lt;T&gt;.</returns>
    public static EqualConstraint UsingReadOnlyMemoryComparer<T>(this EqualConstraint constraint)
        where T : IComparable<T>
    {
        return constraint.Using(new ReadOnlyMemoryComparer<T>());
    }
}

/// <summary>
/// Comparer for ReadOnlyMemory&lt;T&gt;. Compares sequences by value.
/// </summary>
/// <typeparam name="T">
/// The type of elements in the ReadOnlyMemory.
/// </typeparam>
public class ReadOnlyMemoryComparer<T> : IComparer<ReadOnlyMemory<T>>
    where T : IComparable<T>
{
    /// <inheritdoc />
    public int Compare(ReadOnlyMemory<T> x, ReadOnlyMemory<T> y)
    {
        // Check if sequences are equal
        var xSpan = x.Span;
        var ySpan = y.Span;

        // Optimized case for IEquatable implementations
        if (typeof(IEquatable<T>).IsAssignableFrom(typeof(T)))
        {
            var areEqual = xSpan.SequenceEqual(ySpan);
            if (areEqual)
            {
                return 0; // Sequences are equal
            }
        }
        else
        {
            // Manual equality check for non-IEquatable types
            if (xSpan.Length == ySpan.Length)
            {
                var areEqual = true;
                for (var i = 0; i < xSpan.Length; i++)
                {
                    if (!EqualityComparer<T>.Default.Equals(xSpan[i], ySpan[i]))
                    {
                        areEqual = false;
                        break;
                    }
                }

                if (areEqual)
                {
                    return 0; // Sequences are equal
                }
            }
        }

        // For non-equal sequences, we need to return a consistent ordering
        // First compare lengths
        if (x.Length != y.Length)
            return x.Length.CompareTo(y.Length);

        // Same length but different content - compare first differing element
        for (var i = 0; i < x.Length; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(xSpan[i], ySpan[i]))
            {
                return xSpan[i].CompareTo(ySpan[i]);
            }
        }

        // Should never reach here if not equal
        return 0;
    }
}
