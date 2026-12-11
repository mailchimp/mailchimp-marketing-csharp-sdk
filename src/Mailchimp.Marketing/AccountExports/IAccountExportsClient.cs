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

public partial interface IAccountExportsClient
{
    /// <summary>
    /// Get a list of account exports for a given account.
    /// </summary>
    Task<Pager<ListAccountExportsResponseExportsItem>> ListAsync(
        ListAccountExportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new account export in your Mailchimp account.
    /// </summary>
    WithRawResponseTask<CreateAccountExportsResponse> CreateAsync(
        CreateAccountExportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get information about a specific account export.
    /// </summary>
    WithRawResponseTask<GetAccountExportsResponse> GetAsync(
        GetAccountExportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
