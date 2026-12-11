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

[Serializable]
public record CreateBatchesRequestOperationsItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// A string containing the JSON body to use with the request.
    /// </summary>
    [JsonPropertyName("body")]
    public string? Body { get; set; }

    /// <summary>
    /// Any HTTP headers to include with the request.
    /// </summary>
    [JsonPropertyName("headers")]
    public CreateBatchesRequestOperationsItemHeaders? Headers { get; set; }

    /// <summary>
    /// The HTTP method to use for the operation.
    /// </summary>
    [JsonPropertyName("method")]
    public required CreateBatchesRequestOperationsItemMethod Method { get; set; }

    /// <summary>
    /// An optional client-supplied id returned with the operation results.
    /// </summary>
    [JsonPropertyName("operation_id")]
    public string? OperationId { get; set; }

    /// <summary>
    /// Any request query parameters. Example parameters: {"count":10, "offset":0}
    /// </summary>
    [JsonPropertyName("params")]
    public CreateBatchesRequestOperationsItemParams? Params { get; set; }

    /// <summary>
    /// The relative path to use for the operation.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; set; }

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
