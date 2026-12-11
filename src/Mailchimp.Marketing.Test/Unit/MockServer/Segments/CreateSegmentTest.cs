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

namespace Mailchimp.Marketing.Test.Unit.MockServer.Segments;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateSegmentTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "definition": {
                "conditions": [
                  {
                    "field": "merge0",
                    "op": "contains",
                    "value": [
                      "yahoo.com"
                    ]
                  }
                ],
                "contacts": {
                  "email": {
                    "marketing": [
                      {
                        "sendable": true
                      }
                    ]
                  }
                },
                "match": "all",
                "schema_version": 2
              },
              "list_id": "a1b2c3d4e5",
              "name": "Example Segment"
            }
            """;

        const string mockResponse = """
            {
              "definition": {
                "key": "value"
              },
              "name": "Example Segment"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/segments")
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

        var response = await Client.Segments.CreateSegmentAsync(
            new CreateSegmentRequest
            {
                Definition = new SegmentDefinition
                {
                    Conditions = new global::System.Collections.Generic.List<
                        Dictionary<string, object?>
                    >()
                    {
                        new Dictionary<string, object?>()
                        {
                            { "field", "merge0" },
                            { "op", "contains" },
                            {
                                "value",
                                new global::System.Collections.Generic.List<object?>()
                                {
                                    "yahoo.com",
                                }
                            },
                        },
                    },
                    Contacts = new SegmentDefinitionContacts
                    {
                        Email = new SegmentDefinitionContactsEmail
                        {
                            Marketing =
                                new global::System.Collections.Generic.List<SegmentDefinitionContactsEmailMarketingItem>()
                                {
                                    new SegmentDefinitionContactsEmailMarketingItem
                                    {
                                        Sendable = true,
                                    },
                                },
                        },
                    },
                    Match = SegmentDefinitionMatch.All,
                    SchemaVersion = 2,
                },
                ListId = "a1b2c3d4e5",
                Name = "Example Segment",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
