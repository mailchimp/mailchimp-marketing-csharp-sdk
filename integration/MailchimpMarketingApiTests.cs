// Integration tests for the Mailchimp.Marketing NuGet package.
//
// These tests install the packed SDK (see run.sh) and make real requests to
// https://api.mailchimp.com. They run in order because later steps use IDs from
// earlier ones, and they clean up the member and contact they create.

using System.Security.Cryptography;
using System.Text;
using NUnit.Framework;

namespace Mailchimp.Marketing.IntegrationTests;

[TestFixture, Description("Mailchimp Marketing API")]
public class MailchimpMarketingApiTests
{
    private string _baseEmail = null!;
    private MailchimpClient _client = null!;
    private string _memberEmail = null!;
    private string _contactEmail = null!;

    // An audience's ID is the same as its list's ID.
    private string _listId = null!;
    private string? _contactId;
    private bool _memberCreated;
    private bool _memberDeleted;
    private bool _contactForgotten;

    [OneTimeSetUp]
    public void SetUp()
    {
        var token = Environment.GetEnvironmentVariable("MAILCHIMP_MARKETING_INTEGRATION_TEST_TOKEN");
        var baseEmail = Environment.GetEnvironmentVariable("MAILCHIMP_MARKETING_INTEGRATION_TEST_EMAIL");
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(baseEmail))
        {
            throw new InvalidOperationException(
                "MAILCHIMP_MARKETING_INTEGRATION_TEST_TOKEN and MAILCHIMP_MARKETING_INTEGRATION_TEST_EMAIL must be set"
            );
        }

        _baseEmail = baseEmail;
        _client = new MailchimpClient(token);
        _memberEmail = TaggedEmail("member");
        _contactEmail = TaggedEmail("contact");

        TestContext.Progress.WriteLine($"Member: {_memberEmail}");
        TestContext.Progress.WriteLine($"Contact: {_contactEmail}");
    }

    // If a step fails partway through, still remove what this run created.
    [OneTimeTearDown]
    public async Task CleanUp()
    {
        if (_contactId != null && !_contactForgotten)
        {
            try
            {
                await _client.Audiences.PostAudiencesContactsActionsForgetAsync(
                    new PostAudiencesContactsActionsForgetRequest { AudienceId = _listId, ContactId = _contactId }
                );
            }
            catch (Exception error)
            {
                TestContext.Progress.WriteLine($"Cleanup: forgetting the contact failed: {error.Message}");
            }
        }
        if (_memberCreated && !_memberDeleted)
        {
            try
            {
                await _client.Lists.CreateMemberActionDeletePermanentAsync(
                    new CreateMemberActionDeletePermanentListsRequest
                    {
                        ListId = _listId,
                        SubscriberHash = SubscriberHash(_memberEmail),
                    }
                );
            }
            catch (Exception error)
            {
                TestContext.Progress.WriteLine($"Cleanup: deleting the member failed: {error.Message}");
            }
        }
    }

    [TestCase(TestName = "GET /3.0/ping"), Order(1)]
    public async Task Ping()
    {
        var response = await _client.Ping.ListAsync();
        Assert.That(response.HealthStatus, Is.Not.Null.And.Not.Empty, "ping returned no health_status");
    }

    [TestCase(TestName = "GET /3.0/lists, creating a list if there are none"), Order(2)]
    public async Task ListsOrCreateList()
    {
        var pager = await _client.Lists.ListAsync(new ListListsRequest { Count = 1 });
        var first = pager.CurrentPage.Items.FirstOrDefault();

        if (!string.IsNullOrEmpty(first?.Id))
        {
            _listId = first.Id;
            return;
        }

        var parts = _baseEmail.Split('@', 2);
        var created = await _client.Lists.CreateAsync(
            new CreateListsRequest
            {
                Name = "SDK integration tests",
                Contact = new CreateListsRequestContact
                {
                    Company = "Mailchimp",
                    Address1 = "405 N Angier Ave NE",
                    City = "Atlanta",
                    State = "GA",
                    Zip = "30308",
                    Country = "US",
                },
                PermissionReminder =
                    "You are receiving this because this address is used for SDK integration tests.",
                CampaignDefaults = new CreateListsRequestCampaignDefaults
                {
                    FromName = "Mailchimp SDK integration tests",
                    FromEmail = $"{parts[0]}@{parts[1]}",
                    Subject = "SDK integration tests",
                    Language = "en",
                },
                EmailTypeOption = false,
            }
        );
        Assert.That(created.Id, Is.Not.Null.And.Not.Empty, "creating a list returned no id");
        _listId = created.Id!;
    }

    [TestCase(TestName = "GET /3.0/lists/{list_id}"), Order(3)]
    public async Task GetList()
    {
        var list = await _client.Lists.GetAsync(new GetListsRequest { ListId = _listId });
        Assert.That(list.Id, Is.EqualTo(_listId));
    }

    [TestCase(TestName = "POST /3.0/lists/{list_id}/members"), Order(4)]
    public async Task CreateMember()
    {
        var member = await _client.Lists.CreateMemberAsync(
            new CreateMemberListsRequest
            {
                ListId = _listId,
                EmailAddress = _memberEmail,
                Status = CreateMemberListsRequestStatus.Subscribed,
            }
        );
        _memberCreated = true;
        Assert.That(member.EmailAddress?.ToLowerInvariant(), Is.EqualTo(_memberEmail));
        Assert.That(member.Status, Is.EqualTo(ListMembersStatus.Subscribed));
    }

    [TestCase(TestName = "POST /3.0/audiences/{audience_id}/contacts"), Order(5)]
    public async Task CreateContact()
    {
        var contact = await _client.Audiences.CreateAudienceContactAsync(
            new CreateAudienceContactRequest
            {
                AudienceId = _listId,
                EmailChannel = new CreateAudienceContactRequestEmailChannel
                {
                    Email = _contactEmail,
                    MarketingConsent = new CreateAudienceContactRequestEmailChannelMarketingConsent
                    {
                        Status = CreateAudienceContactRequestEmailChannelMarketingConsentStatus.Confirmed,
                    },
                },
            }
        );
        Assert.That(contact.Id, Is.Not.Null.And.Not.Empty, "creating a contact returned no id");
        _contactId = contact.Id;
    }

    [TestCase(TestName = "GET /3.0/audiences/{audience_id}/contacts/{contact_id} has source API - Generic"), Order(6)]
    public async Task GetContact()
    {
        var contact = await _client.Audiences.GetAudienceContactAsync(
            new GetAudienceContactRequest { AudienceId = _listId, ContactId = _contactId! }
        );
        Assert.That(contact.Id, Is.EqualTo(_contactId));
        Assert.That(contact.Source?.Name, Is.EqualTo("API - Generic"));
    }

    [TestCase(TestName = "PATCH /3.0/audiences/{audience_id}/contacts/{contact_id} sets FNAME"), Order(7)]
    public async Task PatchContact()
    {
        var contact = await _client.Audiences.PatchAudienceContactAsync(
            new PatchAudienceContactRequest
            {
                AudienceId = _listId,
                ContactId = _contactId!,
                MergeFields = new() { ["FNAME"] = "Freddie" },
            }
        );
        Assert.That(contact.MergeFields, Does.ContainKey("FNAME"), "the contact has no FNAME merge field");
        var firstName = contact.MergeFields!["FNAME"];
        Assert.That(firstName.IsT1, Is.True, "FNAME is not a string");
        Assert.That(firstName.AsT1, Is.EqualTo("Freddie"));
    }

    [TestCase(TestName = "POST /3.0/audiences/{audience_id}/contacts/{contact_id}/actions/forget"), Order(8)]
    public async Task ForgetContact()
    {
        await _client.Audiences.PostAudiencesContactsActionsForgetAsync(
            new PostAudiencesContactsActionsForgetRequest { AudienceId = _listId, ContactId = _contactId! }
        );
        _contactForgotten = true;
    }

    [TestCase(TestName = "POST /3.0/lists/{list_id}/members/{subscriber_hash}/actions/delete-permanent"), Order(9)]
    public async Task DeleteMemberPermanently()
    {
        await _client.Lists.CreateMemberActionDeletePermanentAsync(
            new CreateMemberActionDeletePermanentListsRequest
            {
                ListId = _listId,
                SubscriberHash = SubscriberHash(_memberEmail),
            }
        );
        _memberDeleted = true;
    }

    [TestCase(TestName = "GET /3.0/batches"), Order(10)]
    public async Task ListBatches()
    {
        var pager = await _client.Batches.ListAsync(new ListBatchesRequest { Count = 1 });
        Assert.That(pager.CurrentPage.Items, Is.Not.Null);
    }

    [TestCase(TestName = "GET /3.0/ecommerce/stores"), Order(11)]
    public async Task ListStores()
    {
        var pager = await _client.Ecommerce.ListStoresAsync(new ListStoresEcommerceRequest { Count = 1 });
        Assert.That(pager.CurrentPage.Items, Is.Not.Null);
    }

    // Tag each run's addresses so parallel or repeated runs never collide.
    private static readonly string RunId = MakeRunId();

    private static string MakeRunId()
    {
        var githubRunId = Environment.GetEnvironmentVariable("GITHUB_RUN_ID");
        if (string.IsNullOrEmpty(githubRunId))
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        }
        var attempt = Environment.GetEnvironmentVariable("GITHUB_RUN_ATTEMPT");
        return $"{githubRunId}-{(string.IsNullOrEmpty(attempt) ? "1" : attempt)}";
    }

    private string TaggedEmail(string tag)
    {
        var parts = _baseEmail.Split('@', 2);
        return $"{parts[0]}+csharp-{tag}-{RunId}@{parts[1]}".ToLowerInvariant();
    }

    private static string SubscriberHash(string email)
    {
        var digest = MD5.HashData(Encoding.UTF8.GetBytes(email.ToLowerInvariant()));
        return Convert.ToHexString(digest).ToLowerInvariant();
    }
}
