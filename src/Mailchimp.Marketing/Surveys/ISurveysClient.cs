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

public partial interface ISurveysClient
{
    /// <summary>
    /// Utilize the List ID and Survey ID to generate a Campaign that links to your survey.
    /// </summary>
    WithRawResponseTask<Campaign> CreateListSurveyActionCreateEmailAsync(
        CreateListSurveyActionCreateEmailSurveysRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Publish a survey that is in draft, unpublished, or has been previously published and edited.
    /// </summary>
    WithRawResponseTask<object> CreateListSurveyActionPublishAsync(
        CreateListSurveyActionPublishSurveysRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Unpublish a survey that has been published.
    /// </summary>
    WithRawResponseTask<object> CreateListSurveyActionUnpublishAsync(
        CreateListSurveyActionUnpublishSurveysRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
