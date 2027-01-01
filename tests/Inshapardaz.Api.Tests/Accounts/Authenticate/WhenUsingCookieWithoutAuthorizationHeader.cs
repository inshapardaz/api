using Inshapardaz.Api.Tests.Framework.Asserts;
using Inshapardaz.Api.Tests.Framework.Dto;
using Inshapardaz.Api.Tests.Framework.Helpers;
using FluentAssertions;
using NUnit.Framework;
using Inshapardaz.Api.Views.Accounts;

namespace Inshapardaz.Api.Tests.Accounts.Authenticate
{
    // Real browser clients (library-editor, library-ui) never send an Authorization header --
    // they authenticate purely via the httpOnly cookies /accounts/authenticate sets on the
    // response, relying on the browser to resend them automatically (withCredentials: true).
    // Every other test in this suite instead authenticates by attaching a bearer token to
    // Client.DefaultRequestHeaders.Authorization (see TestBase), so none of them actually
    // exercise that cookie-only path end to end. This one does, with no Authorization header
    // ever set on the client.
    [TestFixture]
    public class WhenUsingCookieWithoutAuthorizationHeader : TestBase
    {
        private HttpResponseMessage _authenticateResponse;
        private HttpResponseMessage _response;
        private AccountDto _account;

        [OneTimeSetUp]
        public async Task Setup()
        {
            var password = RandomData.String;
            _account = AccountBuilder.WithPassword(password).Verified().Build();

            _authenticateResponse = await Client.PostObject("/accounts/authenticate", new AuthenticateRequest { Email = _account.Email, Password = password });

            // No Authorization header is set anywhere on Client -- only the cookies the response
            // above just set (WebApplicationFactory's client handles and resends them by default).
            _response = await Client.GetAsync("/accounts/user");
        }

        [Test]
        public void ShouldAuthenticateSuccessfully() => _authenticateResponse.ShouldBeOk();

        [Test]
        public void ShouldAcceptTheCookieAsAuthentication() => _response.ShouldBeOk();

        [Test]
        public async Task ShouldReturnTheAuthenticatedAccount()
        {
            var account = await _response.GetContent<AccountView>();
            account.Email.Should().Be(_account.Email);
        }
    }
}
