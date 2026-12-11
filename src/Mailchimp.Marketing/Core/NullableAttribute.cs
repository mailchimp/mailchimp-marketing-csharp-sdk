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
/// Marks a property as nullable in the OpenAPI specification.
/// When applied to <c>Optional&lt;T&gt;</c> properties, this indicates that null values should be
/// written to JSON when the optional is defined with null.
/// </summary>
/// <remarks>
/// For regular (required) properties:
/// - Without [Nullable]: null values are invalid (omit from JSON at runtime)
/// - With [Nullable]: null values are written to JSON
///
/// For <c>Optional&lt;T&gt;</c> properties (also marked with [Optional]):
/// - Without [Nullable]: <c>Optional&lt;T&gt;.Of(null)</c> → omit from JSON (runtime edge case)
/// - With [Nullable]: <c>Optional&lt;T?&gt;.Of(null)</c> → write null to JSON
/// </remarks>
[global::System.AttributeUsage(global::System.AttributeTargets.Property, AllowMultiple = false)]
public class NullableAttribute : global::System.Attribute { }
