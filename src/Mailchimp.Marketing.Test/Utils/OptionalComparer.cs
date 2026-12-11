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

using Mailchimp.Marketing.Core;
using NUnit.Framework.Constraints;
using OneOf;

namespace NUnit.Framework;

/// <summary>
/// Extensions for EqualConstraint to handle Optional values.
/// </summary>
public static class OptionalComparerExtensions
{
    /// <summary>
    /// Modifies the EqualConstraint to handle Optional instances by comparing their IsDefined state and inner values.
    /// This works alongside other comparison modifiers like UsingPropertiesComparer.
    /// </summary>
    /// <param name="constraint">The EqualConstraint to modify.</param>
    /// <returns>The same constraint instance for method chaining.</returns>
    public static EqualConstraint UsingOptionalComparer(this EqualConstraint constraint)
    {
        // Register a comparer factory for IOptional types
        constraint.Using<IOptional>(
            (x, y) =>
            {
                // Both must have the same IsDefined state
                if (x.IsDefined != y.IsDefined)
                {
                    return false;
                }

                // If both are undefined, they're equal
                if (!x.IsDefined)
                {
                    return true;
                }

                // Both are defined, compare their boxed values
                var xValue = x.GetBoxedValue();
                var yValue = y.GetBoxedValue();

                // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
                if (xValue is null && yValue is null)
                {
                    return true;
                }

                if (xValue is null || yValue is null)
                {
                    return false;
                }

                // Use NUnit's property comparer for the inner values
                var propertiesComparer = new NUnitEqualityComparer();
                var tolerance = Tolerance.Default;
                propertiesComparer.CompareProperties = true;
                // Add OneOf comparer to handle nested OneOf values (e.g., in Lists within Optional<T>)
                propertiesComparer.ExternalComparers.Add(
                    new OneOfEqualityAdapter(propertiesComparer)
                );
                return propertiesComparer.AreEqual(xValue, yValue, ref tolerance);
            }
        );

        return constraint;
    }

    /// <summary>
    /// EqualityAdapter for comparing IOneOf instances within NUnitEqualityComparer.
    /// This enables recursive comparison of nested OneOf values within <c>Optional&lt;T&gt;</c> types.
    /// </summary>
    private class OneOfEqualityAdapter : EqualityAdapter
    {
        private readonly NUnitEqualityComparer _comparer;

        public OneOfEqualityAdapter(NUnitEqualityComparer comparer)
        {
            _comparer = comparer;
        }

        public override bool CanCompare(object? x, object? y)
        {
            return x is IOneOf && y is IOneOf;
        }

        public override bool AreEqual(object? x, object? y)
        {
            var oneOfX = (IOneOf?)x;
            var oneOfY = (IOneOf?)y;

            // ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (oneOfX?.Value is null && oneOfY?.Value is null)
            {
                return true;
            }

            if (oneOfX?.Value is null || oneOfY?.Value is null)
            {
                return false;
            }

            var tolerance = Tolerance.Default;
            return _comparer.AreEqual(oneOfX.Value, oneOfY.Value, ref tolerance);
        }
    }
}
