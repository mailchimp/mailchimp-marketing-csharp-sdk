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

using global::System.Net;
using Mailchimp.Marketing.Core;
using NUnit.Framework;
using SystemTask = global::System.Threading.Tasks.Task;

namespace Mailchimp.Marketing.Test.Core.Pagination;

[TestFixture(Category = "Pagination")]
public class HasNextPageOffsetTest
{
    [Test]
    public async SystemTask OffsetPagerShouldWorkWithHasNextPage()
    {
        var responses = new List<Response>
        {
            new()
            {
                Data = new() { Items = ["item1", "item2"] },
                HasNext = true,
            },
            new()
            {
                Data = new() { Items = ["item1", "item2"] },
                HasNext = true,
            },
            new()
            {
                Data = new() { Items = ["item1"] },
                HasNext = false,
            },
        }.GetEnumerator();
        Pager<object> pager = await OffsetPager<
            Request,
            object?,
            Response,
            int,
            object?,
            object
        >.CreateInstanceAsync(
            new Request { Pagination = new Pagination { Page = 1 } },
            null,
            (_, _, _) =>
            {
                responses.MoveNext();
                return SystemTask.FromResult(Wrap(responses.Current));
            },
            request => request?.Pagination?.Page ?? 0,
            (request, offset) =>
            {
                request.Pagination ??= new();
                request.Pagination.Page = offset;
            },
            null,
            response => response?.Data?.Items?.ToList(),
            response => response.HasNext
        );

        var pageCounter = 0;
        var itemCounter = 0;
        await foreach (var page in pager.AsPagesAsync())
        {
            pageCounter++;
            itemCounter += page.Items.Count;
        }

        Assert.Multiple(() =>
        {
            Assert.That(pageCounter, Is.EqualTo(3));
            Assert.That(itemCounter, Is.EqualTo(5));
        });
    }

    private class Request
    {
        public Pagination? Pagination { get; set; }
    }

    private class Pagination
    {
        public int Page { get; set; }
    }

    private class Response
    {
        public Data? Data { get; set; }
        public bool HasNext { get; set; }
    }

    private class Data
    {
        public IEnumerable<string>? Items { get; set; }
    }

    private static WithRawResponse<Response> Wrap(Response response) =>
        new()
        {
            Data = response,
            RawResponse = new RawResponse
            {
                StatusCode = HttpStatusCode.OK,
                Url = new Uri("https://localhost"),
                Headers = default,
            },
        };
}
