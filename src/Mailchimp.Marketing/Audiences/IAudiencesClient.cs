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

public partial interface IAudiencesClient
{
    /// <summary>
    /// Get a list of omni-channel contacts for a given audience.
    /// </summary>
    WithRawResponseTask<GetAudienceContactListResponse> GetAudienceContactListAsync(
        GetAudienceContactListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new omni-channel contact for an audience.
    /// </summary>
    WithRawResponseTask<AudiencesContact> CreateAudienceContactAsync(
        CreateAudienceContactRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a specific omni-channel contact in an audience.
    /// </summary>
    WithRawResponseTask<AudiencesContact> GetAudienceContactAsync(
        GetAudienceContactRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deletes a contact from the specified audience. This action is permanent and cannot be undone. Before calling this endpoint, you are responsible for exporting any contact or audience data you may need to retain. A successful request returns 204 No Content with an empty body. This endpoint removes the contact from the audience but is not designed to address data subject erasure requests, and the contact can be added or imported again later. If you need to permanently delete a contact's personal data and prevent the contact from being re-imported, use Delete list member (POST /3.0/lists/{list_id}/members/{subscriber_hash}/actions/delete-permanent).
    /// </summary>
    WithRawResponseTask DeleteAudienceContactAsync(
        DeleteAudienceContactRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update an existing omni-channel contact.
    /// </summary>
    WithRawResponseTask<AudiencesContact> PatchAudienceContactAsync(
        PatchAudienceContactRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archives a Contact.
    /// </summary>
    WithRawResponseTask PostAudiencesContactsActionsArchiveAsync(
        PostAudiencesContactsActionsArchiveRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Forgets a Contact.
    /// </summary>
    WithRawResponseTask PostAudiencesContactsActionsForgetAsync(
        PostAudiencesContactsActionsForgetRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
