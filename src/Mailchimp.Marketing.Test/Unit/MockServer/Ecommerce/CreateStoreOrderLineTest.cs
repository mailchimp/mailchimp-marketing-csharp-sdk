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
public class CreateStoreOrderLineTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "id": "id",
              "price": 1.1,
              "product_id": "product_id",
              "product_variant_id": "product_variant_id",
              "quantity": 1
            }
            """;

        const string mockResponse = """
            {
              "discount": 1.1,
              "price": 1.1,
              "product_id": "product_id",
              "product_variant_id": "product_variant_id",
              "quantity": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/ecommerce/stores/store_id/orders/order_id/lines")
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

        var response = await Client.Ecommerce.CreateStoreOrderLineAsync(
            new CreateStoreOrderLineEcommerceRequest
            {
                StoreId = "store_id",
                OrderId = "order_id",
                Id = "id",
                Price = 1.1,
                ProductId = "product_id",
                ProductVariantId = "product_variant_id",
                Quantity = 1,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
