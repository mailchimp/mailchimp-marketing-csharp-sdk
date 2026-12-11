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

namespace Mailchimp.Marketing;

public partial interface IVerifiedDomainsClient
{
    /// <summary>
    /// Get all of the sending domains on the account.
    /// </summary>
    WithRawResponseTask<ListVerifiedDomainsResponse> ListAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add a domain to the account.
    /// </summary>
    WithRawResponseTask<CreateVerifiedDomainsResponse> CreateAsync(
        CreateVerifiedDomainsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the details for a single domain on the account.
    /// </summary>
    WithRawResponseTask<GetVerifiedDomainsResponse> GetAsync(
        GetVerifiedDomainsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a verified domain from the account.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteVerifiedDomainsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Verify a domain for sending.
    /// </summary>
    WithRawResponseTask<CreateActionVerifyVerifiedDomainsResponse> CreateActionVerifyAsync(
        CreateActionVerifyVerifiedDomainsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
