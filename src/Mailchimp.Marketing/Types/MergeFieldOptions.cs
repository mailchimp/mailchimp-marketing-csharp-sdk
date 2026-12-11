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
/// Extra options for some merge field types.
/// </summary>
[Serializable]
public record MergeFieldOptions : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// In a radio or dropdown non-group field, the available options for contacts to pick from.
    /// </summary>
    [JsonPropertyName("choices")]
    public IEnumerable<string>? Choices { get; set; }

    /// <summary>
    /// In a date or birthday field, the format of the date.
    /// </summary>
    [JsonPropertyName("date_format")]
    public string? DateFormat { get; set; }

    /// <summary>
    /// In an address field, the default country code if none supplied.
    /// </summary>
    [JsonPropertyName("default_country")]
    public int? DefaultCountry { get; set; }

    /// <summary>
    /// In a phone field, the phone number type: US or International.
    /// </summary>
    [JsonPropertyName("phone_format")]
    public string? PhoneFormat { get; set; }

    /// <summary>
    /// In a text field, the default length of the text field.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("size")]
    public int? Size { get; set; }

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
