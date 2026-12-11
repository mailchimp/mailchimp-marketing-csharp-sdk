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
/// Determines if the campaign qualifies for the Campaign Resend Shortcuts. Only included when query parameter `include_resend_shortcuts` is `true`.
/// </summary>
[Serializable]
public record CampaignsResendShortcutEligibility : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Determines if the campaign qualifies to be resent to new subscribers.
    /// </summary>
    [JsonPropertyName("to_new_subscribers")]
    public CampaignsResendShortcutEligibilityToNewSubscribers? ToNewSubscribers { get; set; }

    /// <summary>
    /// Determines if the campaign qualifies to be resent to non-clickers.
    /// </summary>
    [JsonPropertyName("to_non_clickers")]
    public CampaignsResendShortcutEligibilityToNonClickers? ToNonClickers { get; set; }

    /// <summary>
    /// Determines if the campaign qualifies to be resent to non-openers.
    /// </summary>
    [JsonPropertyName("to_non_openers")]
    public CampaignsResendShortcutEligibilityToNonOpeners? ToNonOpeners { get; set; }

    /// <summary>
    /// Determines if the campaign qualifies to be resent to non-purchasers.
    /// </summary>
    [JsonPropertyName("to_non_purchasers")]
    public CampaignsResendShortcutEligibilityToNonPurchasers? ToNonPurchasers { get; set; }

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
