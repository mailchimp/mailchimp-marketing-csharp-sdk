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

public partial interface IConnectedSitesClient
{
    /// <summary>
    /// Get all connected sites in an account.
    /// </summary>
    Task<Pager<ConnectedSite>> ListAsync(
        ListConnectedSitesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new Mailchimp connected site.
    /// </summary>
    WithRawResponseTask<ConnectedSite> CreateAsync(
        CreateConnectedSitesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get information about a specific connected site.
    /// </summary>
    WithRawResponseTask<ConnectedSite> GetAsync(
        GetConnectedSitesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Remove a connected site from your Mailchimp account.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        DeleteConnectedSitesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a connected site. Only `list_id` can be updated. If the Mailchimp tracking pixel is enabled, its settings are refreshed to use the new list. If that refresh fails, the `list_id` change is kept and an error is returned; retrying the request is safe.
    /// </summary>
    WithRawResponseTask<ConnectedSite> PatchConnectedSitesIdAsync(
        PatchConnectedSitesIdRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Verify that the connected sites script has been installed, either via the script URL or fragment.
    /// </summary>
    WithRawResponseTask CreateActionVerifyScriptInstallationAsync(
        CreateActionVerifyScriptInstallationConnectedSitesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Enable the Mailchimp tracking pixel for a connected site. The connected site should have an associated list (`list_id`, set when creating or updating the connected site); enabling may fail with a 400 error if no list is associated.
    /// </summary>
    WithRawResponseTask PostConnectedSitesIdActionsEnablePixelAsync(
        PostConnectedSitesIdActionsEnablePixelRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Disable the Mailchimp tracking pixel for a connected site.
    /// </summary>
    WithRawResponseTask PostConnectedSitesIdActionsDisablePixelAsync(
        PostConnectedSitesIdActionsDisablePixelRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
