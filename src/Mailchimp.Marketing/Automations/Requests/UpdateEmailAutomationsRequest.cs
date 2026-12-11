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
public record UpdateEmailAutomationsRequest
{
    /// <summary>
    /// The unique id for the Automation workflow.
    /// </summary>
    [JsonIgnore]
    public required string WorkflowId { get; set; }

    /// <summary>
    /// The unique id for the Automation workflow email.
    /// </summary>
    [JsonIgnore]
    public required string WorkflowEmailId { get; set; }

    /// <summary>
    /// The delay settings for an automation email.
    /// </summary>
    [JsonPropertyName("delay")]
    public UpdateEmailAutomationsRequestDelay? Delay { get; set; }

    /// <summary>
    /// Settings for the campaign including the email subject, from name, and from email address.
    /// </summary>
    [JsonPropertyName("settings")]
    public UpdateEmailAutomationsRequestSettings? Settings { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
