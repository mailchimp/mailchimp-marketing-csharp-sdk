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
using OneOf;

namespace Mailchimp.Marketing;

/// <summary>
/// An object representing all segmentation options. This object should contain a `saved_segment_id` to use an existing segment, or you can create a new segment by including both `match` and `conditions` options.
/// </summary>
[Serializable]
public record AutomationWorkflowEmailRecipientsSegmentOpts : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("conditions")]
    public IEnumerable<SegmentTypeItem>? Conditions { get; set; }

    /// <summary>
    /// Segment match type.
    /// </summary>
    [JsonPropertyName("match")]
    public AutomationWorkflowEmailRecipientsSegmentOptsMatch? Match { get; set; }

    /// <summary>
    /// The prebuilt segment id, if a prebuilt segment has been designated for this campaign.
    /// </summary>
    [JsonPropertyName("prebuilt_segment_id")]
    public string? PrebuiltSegmentId { get; set; }

    /// <summary>
    /// The id for an existing saved segment.
    /// </summary>
    [JsonPropertyName("saved_segment_id")]
    public OneOf<int, string>? SavedSegmentId { get; set; }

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
