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
public class CreateMergeFieldTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "name": "name",
              "type": "text"
            }
            """;

        const string mockResponse = """
            {
              "default_value": "default_value",
              "display_order": 1,
              "help_text": "help_text",
              "name": "name",
              "options": {
                "choices": [
                  "First Choice",
                  "Second Choice",
                  "Third Choice"
                ],
                "date_format": "date_format",
                "default_country": 1,
                "phone_format": "phone_format"
              },
              "public": true,
              "required": true,
              "tag": "tag"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/lists/list_id/merge-fields")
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

        var response = await Client.Lists.CreateMergeFieldAsync(
            new CreateMergeFieldListsRequest
            {
                ListId = "list_id",
                Name = "name",
                Type = CreateMergeFieldListsRequestType.Text,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
