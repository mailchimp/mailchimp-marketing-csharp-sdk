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

using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Mailchimp.Marketing.Core;

namespace Mailchimp.Marketing;

/// <summary>
/// The delay settings for an automation email.
/// </summary>
[Serializable]
public record UpdateEmailAutomationsRequestDelay : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The action that triggers the delay of an automation emails.
    /// </summary>
    [JsonPropertyName("action")]
    public required UpdateEmailAutomationsRequestDelayAction Action { get; set; }

    /// <summary>
    /// The delay amount for an automation email.
    /// </summary>
    [JsonPropertyName("amount")]
    public int? Amount { get; set; }

    /// <summary>
    /// Whether the delay settings describe before or after the delay action of an automation email.
    /// </summary>
    [JsonPropertyName("direction")]
    public UpdateEmailAutomationsRequestDelayDirection? Direction { get; set; }

    /// <summary>
    /// The type of delay for an automation email.
    /// </summary>
    [JsonPropertyName("type")]
    public UpdateEmailAutomationsRequestDelayType? Type { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
