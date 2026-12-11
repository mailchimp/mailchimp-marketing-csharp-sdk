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

namespace Mailchimp.Marketing;

public partial interface IBatchWebhooksClient
{
    /// <summary>
    /// Get all webhooks that have been configured for batches.
    /// </summary>
    Task<Pager<BatchWebhook>> ListAsync(
        ListBatchWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Configure a webhook that will fire whenever any batch request completes processing.  You may only have a maximum of 20 batch webhooks.
    /// </summary>
    WithRawResponseTask<CreateBatchWebhooksResponse> CreateAsync(
        CreateBatchWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get information about a specific batch webhook.
    /// </summary>
    WithRawResponseTask<BatchWebhook> GetAsync(
        GetBatchWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Remove a batch webhook. Webhooks will no longer be sent to the given URL.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteBatchWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a webhook that will fire whenever any batch request completes processing.
    /// </summary>
    WithRawResponseTask<BatchWebhook> UpdateAsync(
        UpdateBatchWebhooksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
