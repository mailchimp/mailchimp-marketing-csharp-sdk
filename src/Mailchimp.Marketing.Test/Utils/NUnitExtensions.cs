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
public static class NUnitExtensions
{
    /// <summary>
    /// Modifies the EqualConstraint to use our own set of default comparers.
    /// </summary>
    /// <param name="constraint"></param>
    /// <returns></returns>
    public static EqualConstraint UsingDefaults(this EqualConstraint constraint) =>
        constraint
            .UsingPropertiesComparer()
            .UsingReadOnlyMemoryComparer<int>()
            .UsingReadOnlyMemoryComparer<uint>()
            .UsingReadOnlyMemoryComparer<long>()
            .UsingReadOnlyMemoryComparer<ulong>()
            .UsingReadOnlyMemoryComparer<string>()
            .UsingReadOnlyMemoryComparer<bool>()
            .UsingReadOnlyMemoryComparer<float>()
            .UsingReadOnlyMemoryComparer<double>()
            .UsingOneOfComparer()
            .UsingJsonElementComparer()
            .UsingOptionalComparer()
            .UsingObjectDictionaryComparer()
            .UsingAdditionalPropertiesComparer()
            .UsingJsonSerializationComparer();
}
