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

public partial interface IMailchimpClient
{
    public IRootClient Root { get; }
    public IAccountExportsClient AccountExports { get; }
    public IActivityFeedClient ActivityFeed { get; }
    public IAudiencesClient Audiences { get; }
    public ISegmentsClient Segments { get; }
    public IAuthorizedAppsClient AuthorizedApps { get; }
    public IAutomationsClient Automations { get; }
    public IBatchWebhooksClient BatchWebhooks { get; }
    public IBatchesClient Batches { get; }
    public ICampaignFoldersClient CampaignFolders { get; }
    public ICampaignsClient Campaigns { get; }
    public IConnectedSitesClient ConnectedSites { get; }
    public IConversationsClient Conversations { get; }
    public ICustomerJourneysClient CustomerJourneys { get; }
    public IEcommerceClient Ecommerce { get; }
    public IFacebookAdsClient FacebookAds { get; }
    public IFileManagerClient FileManager { get; }
    public ILandingPagesClient LandingPages { get; }
    public IListsClient Lists { get; }
    public ISurveysClient Surveys { get; }
    public IPingClient Ping { get; }
    public IReportingClient Reporting { get; }
    public IReportsClient Reports { get; }
    public ISearchCampaignsClient SearchCampaigns { get; }
    public ISmsCampaignsClient SmsCampaigns { get; }
    public ISearchMembersClient SearchMembers { get; }
    public ITemplateFoldersClient TemplateFolders { get; }
    public ITemplatesClient Templates { get; }
    public IVerifiedDomainsClient VerifiedDomains { get; }
}
