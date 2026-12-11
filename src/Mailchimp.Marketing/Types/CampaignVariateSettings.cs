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
/// The settings specific to A/B test campaigns.
/// </summary>
[Serializable]
public record CampaignVariateSettings : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Combinations of possible variables used to build emails.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("combinations")]
    public IEnumerable<CampaignVariateSettingsCombinationsItem>? Combinations { get; set; }

    /// <summary>
    /// Descriptions of possible email contents. To set campaign contents, make a PUT request to /campaigns/{campaign_id}/content with the field 'variate_contents'.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("contents")]
    public IEnumerable<string>? Contents { get; set; }

    /// <summary>
    /// The possible from names. The number of from_names provided must match the number of reply_to_addresses. If no from_names are provided, settings.from_name will be used.
    /// </summary>
    [JsonPropertyName("from_names")]
    public IEnumerable<string>? FromNames { get; set; }

    /// <summary>
    /// The possible reply-to addresses. The number of reply_to_addresses provided must match the number of from_names. If no reply_to_addresses are provided, settings.reply_to will be used.
    /// </summary>
    [JsonPropertyName("reply_to_addresses")]
    public IEnumerable<string>? ReplyToAddresses { get; set; }

    /// <summary>
    /// The possible send times to test. The times provided should be in the format YYYY-MM-DD HH:MM:SS. If send_times are provided to test, the test_size will be set to 100% and winner_criteria will be ignored.
    /// </summary>
    [JsonPropertyName("send_times")]
    public IEnumerable<DateTime>? SendTimes { get; set; }

    /// <summary>
    /// The possible subject lines to test. If no subject lines are provided, settings.subject_line will be used.
    /// </summary>
    [JsonPropertyName("subject_lines")]
    public IEnumerable<string>? SubjectLines { get; set; }

    /// <summary>
    /// The percentage of recipients to send the test combinations to, must be a value between 10 and 100.
    /// </summary>
    [JsonPropertyName("test_size")]
    public int? TestSize { get; set; }

    /// <summary>
    /// The number of minutes to wait before choosing the winning campaign. The value of wait_time must be greater than 0 and in whole hours, specified in minutes.
    /// </summary>
    [JsonPropertyName("wait_time")]
    public int? WaitTime { get; set; }

    /// <summary>
    /// The combination that performs the best. This may be determined automatically by click rate, open rate, or total revenue -- or you may choose manually based on the reporting data you find the most valuable. For Multivariate Campaigns testing send_time, winner_criteria is ignored. For Multivariate Campaigns with 'manual' as the winner_criteria, the winner must be chosen in the Mailchimp web application.
    /// </summary>
    [JsonPropertyName("winner_criteria")]
    public required CampaignVariateSettingsWinnerCriteria WinnerCriteria { get; set; }

    /// <summary>
    /// ID of the campaign that was sent to the remaining recipients based on the winning combination.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("winning_campaign_id")]
    public string? WinningCampaignId { get; set; }

    /// <summary>
    /// ID for the winning combination.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("winning_combination_id")]
    public string? WinningCombinationId { get; set; }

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
