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
public record CreateSmsCampaignsRequest
{
    /// <summary>
    /// The name of the campaign.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The numeric ID of the list to send the campaign to.
    /// </summary>
    [JsonPropertyName("list_id")]
    public required int ListId { get; set; }

    /// <summary>
    /// The ID of the folder to place this campaign in.
    /// </summary>
    [JsonPropertyName("folder_id")]
    public string? FolderId { get; set; }

    /// <summary>
    /// The segment IDs to target for this campaign.
    /// </summary>
    [JsonPropertyName("segments")]
    public IEnumerable<int>? Segments { get; set; }

    /// <summary>
    /// The segment IDs to exclude from this campaign.
    /// </summary>
    [JsonPropertyName("excluded_segments")]
    public IEnumerable<int>? ExcludedSegments { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
