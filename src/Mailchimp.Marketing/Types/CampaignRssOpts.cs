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
/// [RSS](https://mailchimp.com/help/share-your-blog-posts-with-mailchimp/) options for a campaign.
/// </summary>
[Serializable]
public record CampaignRssOpts : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether to add CSS to images in the RSS feed to constrain their width in campaigns.
    /// </summary>
    [JsonPropertyName("constrain_rss_img")]
    public bool? ConstrainRssImg { get; set; }

    /// <summary>
    /// The URL for the RSS feed.
    /// </summary>
    [JsonPropertyName("feed_url")]
    public required string FeedUrl { get; set; }

    /// <summary>
    /// The frequency of the RSS Campaign.
    /// </summary>
    [JsonPropertyName("frequency")]
    public required CampaignRssOptsFrequency Frequency { get; set; }

    /// <summary>
    /// The date the campaign was last sent.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("last_sent")]
    public DateTime? LastSent { get; set; }

    /// <summary>
    /// The schedule for sending the RSS Campaign.
    /// </summary>
    [JsonPropertyName("schedule")]
    public CampaignRssOptsSchedule? Schedule { get; set; }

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
