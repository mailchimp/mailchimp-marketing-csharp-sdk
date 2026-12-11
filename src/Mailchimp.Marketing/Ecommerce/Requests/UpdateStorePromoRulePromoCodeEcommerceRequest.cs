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
public record UpdateStorePromoRulePromoCodeEcommerceRequest
{
    /// <summary>
    /// The store id.
    /// </summary>
    [JsonIgnore]
    public required string StoreId { get; set; }

    /// <summary>
    /// The id for the promo rule of a store.
    /// </summary>
    [JsonIgnore]
    public required string PromoRuleId { get; set; }

    /// <summary>
    /// The id for the promo code of a store.
    /// </summary>
    [JsonIgnore]
    public required string PromoCodeId { get; set; }

    /// <summary>
    /// The discount code. Restricted to UTF-8 characters with max length 50.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>
    /// The date and time the promotion was created in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("created_at_foreign")]
    public string? CreatedAtForeign { get; set; }

    /// <summary>
    /// Whether the promo code is currently enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// A unique identifier for the promo code. Restricted to UTF-8 characters with max length 50.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The url that should be used in the promotion campaign restricted to UTF-8 characters with max length 2000.
    /// </summary>
    [JsonPropertyName("redemption_url")]
    public string? RedemptionUrl { get; set; }

    /// <summary>
    /// The date and time the promotion was updated in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("updated_at_foreign")]
    public string? UpdatedAtForeign { get; set; }

    /// <summary>
    /// Number of times promo code has been used.
    /// </summary>
    [JsonPropertyName("usage_count")]
    public int? UsageCount { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
