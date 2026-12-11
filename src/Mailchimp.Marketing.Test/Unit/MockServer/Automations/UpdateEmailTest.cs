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
public class UpdateEmailTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "delay": {
                "action": "previous_campaign_sent",
                "direction": "before",
                "type": "now"
              },
              "recipients": {
                "list_id": "list_id",
                "segment_opts": {
                  "conditions": [
                    {
                      "condition_type": "Aim",
                      "value": "any"
                    }
                  ],
                  "match": "any",
                  "prebuilt_segment_id": "subscribers-female",
                  "saved_segment_id": 1
                }
              },
              "report_summary": {},
              "settings": {
                "authenticate": true,
                "auto_fb_post": [
                  "auto_fb_post"
                ],
                "auto_footer": true,
                "auto_tweet": true,
                "fb_comments": true,
                "from_name": "from_name",
                "inline_css": true,
                "preview_text": "preview_text",
                "reply_to": "reply_to",
                "subject_line": "subject_line",
                "template_id": 1,
                "title": "title"
              },
              "social_card": {
                "description": "description",
                "image_url": "image_url",
                "title": "title"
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
                    .WithPath("/3.0/automations/workflow_id/emails/workflow_email_id")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Automations.UpdateEmailAsync(
            new UpdateEmailAutomationsRequest
            {
                WorkflowId = "workflow_id",
                WorkflowEmailId = "workflow_email_id",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
