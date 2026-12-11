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
using NUnit.Framework;

namespace Mailchimp.Marketing.Test.Unit.MockServer.FacebookAds;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "facebook_ads": [
                {
                  "canceled_at": "2024-01-15T09:30:00.000Z",
                  "create_time": "2024-01-15T09:30:00.000Z",
                  "has_segment": true,
                  "id": "id",
                  "name": "name",
                  "published_time": "2024-01-15T09:30:00.000Z",
                  "recipients": {
                    "segment_opts": {
                      "conditions": [
                        {
                          "condition_type": "Aim",
                          "value": "any"
                        }
                      ],
                      "prebuilt_segment_id": "subscribers-female"
                    }
                  },
                  "show_report": true,
                  "start_time": "2024-01-15T09:30:00.000Z",
                  "status": "save",
                  "type": "regular",
                  "updated_at": "2024-01-15T09:30:00.000Z",
                  "web_id": 1,
                  "email_source_name": "email_source_name",
                  "end_time": "2024-01-15T09:30:00.000Z",
                  "needs_attention": true,
                  "paused_at": "2024-01-15T09:30:00.000Z",
                  "thumbnail": "thumbnail",
                  "was_canceled_by_facebook": true,
                  "budget": {
                    "currency_code": "USD",
                    "duration": 86400,
                    "total_amount": 500
                  },
                  "channel": {
                    "fb_placement_audience": false,
                    "fb_placement_feed": true,
                    "ig_placement_feed": false
                  },
                  "has_audience": true,
                  "has_content": true,
                  "is_connected": true,
                  "site": {
                    "id": 43,
                    "name": "My Connected Site",
                    "url": "www.example.com"
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock.RequestBuilders.Request.Create().WithPath("/3.0/facebook-ads").UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var items = await Client.FacebookAds.ListAsync(new ListFacebookAdsRequest());
        await foreach (var item in items)
        {
            Assert.That(item, Is.Not.Null);
            break; // Only check the first item
        }
    }
}
