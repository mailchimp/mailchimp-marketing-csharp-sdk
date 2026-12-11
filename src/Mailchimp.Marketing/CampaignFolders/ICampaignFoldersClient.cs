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

public partial interface ICampaignFoldersClient
{
    /// <summary>
    /// Get all folders used to organize campaigns.
    /// </summary>
    Task<Pager<CampaignFoldersFoldersItem>> ListAsync(
        ListCampaignFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new campaign folder.
    /// </summary>
    WithRawResponseTask<CampaignFolders> CreateAsync(
        CreateCampaignFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get information about a specific folder used to organize campaigns.
    /// </summary>
    WithRawResponseTask<GetCampaignFoldersResponse> GetAsync(
        GetCampaignFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a specific campaign folder, and mark all the campaigns in the folder as 'unfiled'.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteCampaignFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a specific folder used to organize campaigns.
    /// </summary>
    WithRawResponseTask<UpdateCampaignFoldersResponse> UpdateAsync(
        UpdateCampaignFoldersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
