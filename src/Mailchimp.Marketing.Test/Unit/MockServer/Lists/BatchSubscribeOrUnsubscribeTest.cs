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
using OneOf;

namespace Mailchimp.Marketing.Test.Unit.MockServer.Lists;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class BatchSubscribeOrUnsubscribeTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "members": []
            }
            """;

        const string mockResponse = """
            {
              "error_count": 42,
              "errors": [
                {
                  "email_address": "email_address",
                  "error": "error",
                  "error_code": "ERROR_CONTACT_EXISTS",
                  "field": "field",
                  "field_message": "field_message"
                }
              ],
              "new_members": [
                {
                  "email_address": "email_address",
                  "email_type": "email_type",
                  "interests": {
                    "key": true
                  },
                  "language": "language",
                  "merge_fields": {
                    "key": "value"
                  },
                  "status": "subscribed",
                  "tags": [
                    {}
                  ],
                  "vip": true
                }
              ],
              "total_created": 42,
              "total_updated": 42,
              "updated_members": [
                {
                  "email_address": "email_address",
                  "email_type": "email_type",
                  "interests": {
                    "key": true
                  },
                  "language": "language",
                  "merge_fields": {
                    "key": "value"
                  },
                  "status": "subscribed",
                  "tags": [
                    {}
                  ],
                  "vip": true
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/lists/list_id")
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

        var response = await Client.Lists.BatchSubscribeOrUnsubscribeAsync(
            new BatchSubscribeOrUnsubscribeListsRequest
            {
                ListId = "list_id",
                Members = new global::System.Collections.Generic.List<OneOf<object>>() { },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
