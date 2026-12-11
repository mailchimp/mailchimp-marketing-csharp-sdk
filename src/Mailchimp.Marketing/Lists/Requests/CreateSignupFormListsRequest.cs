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

using global::System.Text.Json.Serialization;
using Mailchimp.Marketing.Core;

namespace Mailchimp.Marketing;

[Serializable]
public record CreateSignupFormListsRequest
{
    /// <summary>
    /// The unique ID for the list.
    /// </summary>
    [JsonIgnore]
    public required string ListId { get; set; }

    /// <summary>
    /// The signup form body content.
    /// </summary>
    [JsonPropertyName("contents")]
    public IEnumerable<CreateSignupFormListsRequestContentsItem>? Contents { get; set; }

    /// <summary>
    /// Options for customizing your signup form header.
    /// </summary>
    [JsonPropertyName("header")]
    public CreateSignupFormListsRequestHeader? Header { get; set; }

    /// <summary>
    /// An array of objects, each representing an element style for the signup form.
    /// </summary>
    [JsonPropertyName("styles")]
    public IEnumerable<CreateSignupFormListsRequestStylesItem>? Styles { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
