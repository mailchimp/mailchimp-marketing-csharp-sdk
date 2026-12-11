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

public partial interface ISegmentsClient
{
    /// <summary>
    /// Get the segments of a list. The response contains only metadata. It includes advanced segments and read-only segments that other Mailchimp tools made, for example Google Analytics segments and segments from the AI segment builder. The `read_only` property of each segment shows if you can update it.
    /// </summary>
    WithRawResponseTask<GetSegmentListResponse> GetSegmentListAsync(
        GetSegmentListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create an advanced segment from a segment definition. The account's plan must include advanced segmentation. If it does not, the API returns a 403 error.
    /// </summary>
    WithRawResponseTask<CreateSegmentResponse> CreateSegmentAsync(
        CreateSegmentRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the metadata of a segment. If the segment is not read-only, the response also contains its definition. Read-only segments do not have a definition.
    /// </summary>
    WithRawResponseTask<GetSegmentResponse> GetSegmentAsync(
        GetSegmentRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete an advanced segment. You cannot delete a read-only segment.
    /// </summary>
    WithRawResponseTask DeleteSegmentAsync(
        DeleteSegmentRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update the name, the definition, or both of an advanced segment. You cannot update a read-only segment. The account's plan must include advanced segmentation. If it does not, the API returns a 403 error. You cannot change `list_id` or `read_only`. If a request includes one of them, the API returns a 400 error.
    /// </summary>
    WithRawResponseTask<UpdateSegmentResponse> UpdateSegmentAsync(
        UpdateSegmentRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Start a snapshot of the members of a segment. The API makes the snapshot in the background. Use Get Segment Snapshot to see its status. To snapshot an advanced segment, the account's plan must include advanced segmentation. If it does not, the API returns a 403 error. Other types of segment do not need advanced segmentation.
    /// </summary>
    WithRawResponseTask<CreateSegmentSnapshotResponse> CreateSegmentSnapshotAsync(
        CreateSegmentSnapshotRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the status of a segment snapshot.
    /// </summary>
    WithRawResponseTask<GetSegmentSnapshotResponse> GetSegmentSnapshotAsync(
        GetSegmentSnapshotRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the contact IDs of the members in a segment snapshot, one page at a time.
    /// </summary>
    WithRawResponseTask<GetSegmentSnapshotContactIdListResponse> GetSegmentSnapshotContactIdListAsync(
        GetSegmentSnapshotContactIdListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the current number of members in a segment. If there is no recent count, the API calculates a new count. The request waits until the count is complete.
    /// </summary>
    WithRawResponseTask<GetSegmentCountResponse> GetSegmentCountAsync(
        GetSegmentCountRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
