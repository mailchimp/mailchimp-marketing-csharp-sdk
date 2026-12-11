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
/// Information about a specific product.
/// </summary>
[Serializable]
public record EcommerceStoresOrdersPost : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The description of a product.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The handle of a product.
    /// </summary>
    [JsonPropertyName("handle")]
    public string? Handle { get; set; }

    /// <summary>
    /// A unique identifier for the product.
    /// </summary>
    [JsonPropertyName("id")]
    public required OneOf<string, int> Id { get; set; }

    /// <summary>
    /// The image URL for a product.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// An array of the product's images.
    /// </summary>
    [JsonPropertyName("images")]
    public IEnumerable<EcommerceStoresOrdersPostImagesItem>? Images { get; set; }

    /// <summary>
    /// The date and time the product was published.
    /// </summary>
    [JsonPropertyName("published_at_foreign")]
    public string? PublishedAtForeign { get; set; }

    /// <summary>
    /// The title of a product.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; set; }

    /// <summary>
    /// The type of product.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The URL for a product.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// An array of the product's variants. At least one variant is required for each product. A variant can use the same `id` and `title` as the parent product.
    /// </summary>
    [JsonPropertyName("variants")]
    public IEnumerable<EcommerceStoresOrdersPostVariantsItem> Variants { get; set; } =
        new global::System.Collections.Generic.List<EcommerceStoresOrdersPostVariantsItem>();

    /// <summary>
    /// The vendor for a product.
    /// </summary>
    [JsonPropertyName("vendor")]
    public string? Vendor { get; set; }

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
