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

using Mailchimp.Marketing;
using Mailchimp.Marketing.Test.Unit.MockServer;
using Mailchimp.Marketing.Test.Utils;
using NUnit.Framework;

namespace Mailchimp.Marketing.Test.Unit.MockServer.Ecommerce;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateStoreProductTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "id": "id",
              "title": "Cat Hat",
              "variants": [
                {
                  "id": "id",
                  "title": "Cat Hat"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "description": "This is a cat hat.",
              "handle": "cat-hat",
              "image_url": "image_url",
              "images": [
                {
                  "id": "id",
                  "url": "url",
                  "variant_ids": [
                    "variant_ids"
                  ]
                }
              ],
              "published_at_foreign": "2015-07-15T19:28:00.000Z",
              "title": "Cat Hat",
              "type": "Accessories",
              "url": "url",
              "variants": [
                {
                  "backorders": "backorders",
                  "image_url": "image_url",
                  "inventory_quantity": 1,
                  "price": 1.1,
                  "sku": "sku",
                  "title": "Cat Hat",
                  "url": "url",
                  "visibility": "visibility"
                }
              ],
              "vendor": "vendor"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/ecommerce/stores/store_id/products")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Ecommerce.CreateStoreProductAsync(
            new CreateStoreProductEcommerceRequest
            {
                StoreId = "store_id",
                Body = new EcommerceStoresOrdersPost
                {
                    Id = "id",
                    Title = "Cat Hat",
                    Variants =
                        new global::System.Collections.Generic.List<EcommerceStoresOrdersPostVariantsItem>()
                        {
                            new EcommerceStoresOrdersPostVariantsItem
                            {
                                Id = "id",
                                Title = "Cat Hat",
                            },
                        },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
