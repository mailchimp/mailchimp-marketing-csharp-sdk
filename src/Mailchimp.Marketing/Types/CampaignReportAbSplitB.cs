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
/// Stats for Campaign B.
/// </summary>
[Serializable]
public record CampaignReportAbSplitB : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Abuse reports for Campaign B.
    /// </summary>
    [JsonPropertyName("abuse_reports")]
    public int? AbuseReports { get; set; }

    /// <summary>
    /// Bounces for Campaign B.
    /// </summary>
    [JsonPropertyName("bounces")]
    public int? Bounces { get; set; }

    /// <summary>
    /// Forwards for Campaign B.
    /// </summary>
    [JsonPropertyName("forwards")]
    public int? Forwards { get; set; }

    /// <summary>
    /// Opens for forwards from Campaign B.
    /// </summary>
    [JsonPropertyName("forwards_opens")]
    public int? ForwardsOpens { get; set; }

    /// <summary>
    /// The last open for Campaign B.
    /// </summary>
    [JsonPropertyName("last_open")]
    public string? LastOpen { get; set; }

    /// <summary>
    /// Opens for Campaign B.
    /// </summary>
    [JsonPropertyName("opens")]
    public int? Opens { get; set; }

    /// <summary>
    /// Recipients clicks for Campaign B.
    /// </summary>
    [JsonPropertyName("recipient_clicks")]
    public int? RecipientClicks { get; set; }

    /// <summary>
    /// Unique opens for Campaign B.
    /// </summary>
    [JsonPropertyName("unique_opens")]
    public int? UniqueOpens { get; set; }

    /// <summary>
    /// Unsubscribes for Campaign B.
    /// </summary>
    [JsonPropertyName("unsubs")]
    public int? Unsubs { get; set; }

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
