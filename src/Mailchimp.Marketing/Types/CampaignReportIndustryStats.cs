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
/// The average campaign statistics for your industry.
/// </summary>
[Serializable]
public record CampaignReportIndustryStats : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The industry abuse rate.
    /// </summary>
    [JsonPropertyName("abuse_rate")]
    public double? AbuseRate { get; set; }

    /// <summary>
    /// The industry bounce rate.
    /// </summary>
    [JsonPropertyName("bounce_rate")]
    public double? BounceRate { get; set; }

    /// <summary>
    /// The industry click rate.
    /// </summary>
    [JsonPropertyName("click_rate")]
    public double? ClickRate { get; set; }

    /// <summary>
    /// The industry open rate.
    /// </summary>
    [JsonPropertyName("open_rate")]
    public double? OpenRate { get; set; }

    /// <summary>
    /// The type of business industry associated with your account. For example: retail, education, etc.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The industry unopened rate.
    /// </summary>
    [JsonPropertyName("unopen_rate")]
    public double? UnopenRate { get; set; }

    /// <summary>
    /// The industry unsubscribe rate.
    /// </summary>
    [JsonPropertyName("unsub_rate")]
    public double? UnsubRate { get; set; }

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
