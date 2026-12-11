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
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "campaign_defaults": {
                "from_email": "from_email",
                "from_name": "from_name",
                "language": "language",
                "subject": "subject"
              },
              "contact": {
                "address1": "address1",
                "city": "city",
                "company": "company",
                "country": "country"
              },
              "email_type_option": true,
              "name": "name",
              "permission_reminder": "permission_reminder"
            }
            """;

        const string mockResponse = """
            {
              "campaign_defaults": {
                "from_email": "from_email",
                "from_name": "from_name",
                "language": "language",
                "subject": "subject"
              },
              "contact": {
                "address1": "address1",
                "address2": "address2",
                "city": "city",
                "company": "company",
                "country": "country",
                "phone": "phone",
                "state": "state",
                "zip": "zip"
              },
              "double_optin": true,
              "email_type_option": true,
              "has_welcome": false,
              "marketing_permissions": true,
              "name": "name",
              "notify_on_subscribe": "notify_on_subscribe",
              "notify_on_unsubscribe": "notify_on_unsubscribe",
              "permission_reminder": "permission_reminder",
              "use_archive_bar": true,
              "visibility": "pub"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/lists")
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

        var response = await Client.Lists.CreateAsync(
            new CreateListsRequest
            {
                CampaignDefaults = new CreateListsRequestCampaignDefaults
                {
                    FromEmail = "from_email",
                    FromName = "from_name",
                    Language = "language",
                    Subject = "subject",
                },
                Contact = new CreateListsRequestContact
                {
                    Address1 = "address1",
                    City = "city",
                    Company = "company",
                    Country = "country",
                },
                EmailTypeOption = true,
                Name = "name",
                PermissionReminder = "permission_reminder",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
