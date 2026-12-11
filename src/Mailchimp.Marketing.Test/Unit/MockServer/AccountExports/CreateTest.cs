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

namespace Mailchimp.Marketing.Test.Unit.MockServer.AccountExports;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "include_stages": [
                "audiences",
                "gallery_files"
              ]
            }
            """;

        const string mockResponse = """
            {
              "download_url": "download_url",
              "export_id": 1,
              "finished": "2024-01-15T09:30:00.000Z",
              "size_in_bytes": 1,
              "started": "2024-01-15T09:30:00.000Z"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/account-exports")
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

        var response = await Client.AccountExports.CreateAsync(
            new CreateAccountExportsRequest
            {
                IncludeStages =
                    new global::System.Collections.Generic.List<CreateAccountExportsRequestIncludeStagesItem>()
                    {
                        CreateAccountExportsRequestIncludeStagesItem.Audiences,
                        CreateAccountExportsRequestIncludeStagesItem.GalleryFiles,
                    },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
