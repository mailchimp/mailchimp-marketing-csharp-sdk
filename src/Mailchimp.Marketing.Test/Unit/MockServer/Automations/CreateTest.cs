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

namespace Mailchimp.Marketing.Test.Unit.MockServer.Automations;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "recipients": {},
              "trigger_settings": {
                "workflow_type": "abandonedBrowse"
              }
            }
            """;

        const string mockResponse = """
            {
              "recipients": {
                "list_id": "list_id",
                "list_name": "list_name",
                "segment_opts": [
                  {
                    "condition_type": "Aim",
                    "value": "any"
                  }
                ],
                "store_id": "1a2df69xxx"
              },
              "report_summary": {},
              "settings": {
                "authenticate": true,
                "auto_footer": true,
                "from_name": "from_name",
                "inline_css": true,
                "reply_to": "reply_to",
                "title": "title",
                "to_name": "to_name",
                "use_conversation": true
              },
              "tracking": {
                "capsule": {
                  "notes": true
                },
                "clicktale": "clicktale",
                "ecomm360": true,
                "goal_tracking": true,
                "google_analytics": "google_analytics",
                "html_clicks": true,
                "opens": true,
                "salesforce": {
                  "campaign": true,
                  "notes": true
                },
                "text_clicks": true
              },
              "trigger_settings": {
                "runtime": {
                  "days": [
                    "sunday"
                  ],
                  "hours": {
                    "type": "send_asap"
                  }
                },
                "workflow_type": "abandonedBrowse"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/3.0/automations")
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

        var response = await Client.Automations.CreateAsync(
            new CreateAutomationsRequest
            {
                Recipients = new CreateAutomationsRequestRecipients(),
                TriggerSettings = new CreateAutomationsRequestTriggerSettings
                {
                    WorkflowType =
                        CreateAutomationsRequestTriggerSettingsWorkflowType.AbandonedBrowse,
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
