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

public partial interface ITemplateFoldersClient
{
    /// <summary>
    /// Get all folders used to organize templates.
    /// </summary>
    Task<Pager<ListTemplateFoldersResponseFoldersItem>> ListAsync(
        ListTemplateFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new template folder.
    /// </summary>
    WithRawResponseTask<CreateTemplateFoldersResponse> CreateAsync(
        CreateTemplateFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get information about a specific folder used to organize templates.
    /// </summary>
    WithRawResponseTask<GetTemplateFoldersResponse> GetAsync(
        GetTemplateFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a specific template folder, and mark all the templates in the folder as 'unfiled'.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteTemplateFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a specific folder used to organize templates.
    /// </summary>
    WithRawResponseTask<UpdateTemplateFoldersResponse> UpdateAsync(
        UpdateTemplateFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
