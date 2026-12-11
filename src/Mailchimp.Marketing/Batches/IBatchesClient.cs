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

public partial interface IBatchesClient
{
    /// <summary>
    /// Get a summary of batch requests that have been made.
    /// </summary>
    Task<Pager<Batch>> ListAsync(
        ListBatchesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Begin processing a batch operations request.
    /// </summary>
    WithRawResponseTask<Batch> CreateAsync(
        CreateBatchesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the status of a batch request.
    /// </summary>
    WithRawResponseTask<Batch> GetAsync(
        GetBatchesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Stops a batch request from running. Since only one batch request is run at a time, this can be used to cancel a long running request. The results of any completed operations will not be available after this call.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteBatchesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
