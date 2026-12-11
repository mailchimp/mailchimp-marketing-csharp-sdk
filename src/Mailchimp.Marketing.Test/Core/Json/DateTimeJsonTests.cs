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

using Mailchimp.Marketing.Core;
using NUnit.Framework;

namespace Mailchimp.Marketing.Test.Core.Json;

[TestFixture]
public class DateTimeJsonTests
{
    [Test]
    public void SerializeDateTime_ShouldMatchExpectedFormat()
    {
        (DateTime dateTime, string expected)[] testCases =
        [
            (
                new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc),
                "\"2023-10-05T14:30:00.000Z\""
            ),
            (new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc), "\"2023-01-01T00:00:00.000Z\""),
            (
                new DateTime(2023, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                "\"2023-12-31T23:59:59.000Z\""
            ),
            (new DateTime(2023, 6, 15, 12, 0, 0, DateTimeKind.Utc), "\"2023-06-15T12:00:00.000Z\""),
            (
                new DateTime(2023, 3, 10, 8, 45, 30, DateTimeKind.Utc),
                "\"2023-03-10T08:45:30.000Z\""
            ),
            (
                new DateTime(2023, 3, 10, 8, 45, 30, 123, DateTimeKind.Utc),
                "\"2023-03-10T08:45:30.123Z\""
            ),
        ];
        foreach (var (dateTime, expected) in testCases)
        {
            var json = JsonUtils.Serialize(dateTime);
            Assert.That(json, Is.EqualTo(expected));
        }
    }

    [Test]
    public void DeserializeDateTime_ShouldMatchExpectedDateTime()
    {
        (DateTime expected, string json)[] testCases =
        [
            (
                new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc),
                "\"2023-10-05T14:30:00.000Z\""
            ),
            (new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc), "\"2023-01-01T00:00:00.000Z\""),
            (
                new DateTime(2023, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                "\"2023-12-31T23:59:59.000Z\""
            ),
            (new DateTime(2023, 6, 15, 12, 0, 0, DateTimeKind.Utc), "\"2023-06-15T12:00:00.000Z\""),
            (
                new DateTime(2023, 3, 10, 8, 45, 30, DateTimeKind.Utc),
                "\"2023-03-10T08:45:30.000Z\""
            ),
            (new DateTime(2023, 3, 10, 8, 45, 30, DateTimeKind.Utc), "\"2023-03-10T08:45:30Z\""),
            (
                new DateTime(2023, 3, 10, 8, 45, 30, 123, DateTimeKind.Utc),
                "\"2023-03-10T08:45:30.123Z\""
            ),
        ];

        foreach (var (expected, json) in testCases)
        {
            var dateTime = JsonUtils.Deserialize<DateTime>(json);
            Assert.That(dateTime, Is.EqualTo(expected));
        }
    }

    [Test]
    public void SerializeNullableDateTime_ShouldMatchExpectedFormat()
    {
        (DateTime? expected, string json)[] testCases =
        [
            (
                new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc),
                "\"2023-10-05T14:30:00.000Z\""
            ),
            (null, "null"),
        ];

        foreach (var (expected, json) in testCases)
        {
            var dateTime = JsonUtils.Deserialize<DateTime?>(json);
            Assert.That(dateTime, Is.EqualTo(expected));
        }
    }

    [Test]
    public void DeserializeNullableDateTime_ShouldMatchExpectedDateTime()
    {
        (DateTime? expected, string json)[] testCases =
        [
            (
                new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc),
                "\"2023-10-05T14:30:00.000Z\""
            ),
            (null, "null"),
        ];

        foreach (var (expected, json) in testCases)
        {
            var dateTime = JsonUtils.Deserialize<DateTime?>(json);
            Assert.That(dateTime, Is.EqualTo(expected));
        }
    }

    [Test]
    public void ShouldSerializeDictionaryWithDateTimeKey()
    {
        var key = new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc);
        var dict = new Dictionary<DateTime, string> { { key, "value_a" } };
        var json = JsonUtils.Serialize(dict);
        Assert.That(json, Does.Contain("2023-10-05T14:30:00.000Z"));
        Assert.That(json, Does.Contain("value_a"));
    }

    [Test]
    public void ShouldDeserializeDictionaryWithDateTimeKey()
    {
        var json = """
            {
                "2023-10-05T14:30:00.000Z": "value_a"
            }
            """;
        var dict = JsonUtils.Deserialize<Dictionary<DateTime, string>>(json);
        Assert.That(dict, Is.Not.Null);
        var key = new DateTime(2023, 10, 5, 14, 30, 0, DateTimeKind.Utc);
        Assert.That(dict![key], Is.EqualTo("value_a"));
    }
}
