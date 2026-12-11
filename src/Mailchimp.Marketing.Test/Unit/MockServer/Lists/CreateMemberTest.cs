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

namespace Mailchimp.Marketing.Test.Unit.MockServer.Lists;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateMemberTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "email_address": "email_address",
              "status": "subscribed"
            }
            """;

        const string mockResponse = """
            {
              "email_address": "email_address",
              "email_type": {
                "key": "value"
              },
              "interests": {
                "key": true
              },
              "language": "language",
              "location": {
                "latitude": 1.1,
                "longitude": 1.1
              },
              "marketing_permissions": [
                {
                  "enabled": true,
                  "marketing_permission_id": "marketing_permission_id",
                  "text": "text"
                }
              ],
              "merge_fields": {
                "key": {
                  "addr1": "addr1",
                  "addr2": "addr2",
                  "city": "city",
                  "state": "state",
                  "zip": "zip",
                  "country": "country"
                }
              },
              "sms_phone_number": "sms_phone_number",
              "sms_subscription_last_updated": "sms_subscription_last_updated",
              "sms_subscription_status": "subscribed",
              "status": "subscribed",
              "tags": [
                {}
              ],
              "unsubscribe_reason": "unsubscribe_reason",
              "vip": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/lists/list_id/members")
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

        var response = await Client.Lists.CreateMemberAsync(
            new CreateMemberListsRequest
            {
                ListId = "list_id",
                EmailAddress = "email_address",
                Status = CreateMemberListsRequestStatus.Subscribed,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
