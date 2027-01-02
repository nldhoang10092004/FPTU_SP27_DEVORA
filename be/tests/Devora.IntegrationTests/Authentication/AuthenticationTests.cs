using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Devora.Data;
using Devora.Data.Entities;
using Devora.IntegrationTests.Infrastructure;
using Devora.Services.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.IntegrationTests.Authentication;

[Collection(ApiCollection.Name)]
public class AuthenticationTests(DevoraApiFactory factory)
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task User_can_sign_in_refresh_and_sign_out()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);

        var firstTokens = await SignInAsync(user.Email.ToUpperInvariant());
        Assert.Equal(HttpStatusCode.NoContent, await GetStatusAsync("buyer", firstTokens.AccessToken));

        var secondTokens = await ReadTokensAsync(await RefreshAsync(firstTokens.RefreshToken));
        Assert.NotEqual(firstTokens.RefreshToken, secondTokens.RefreshToken);
        Assert.Equal(HttpStatusCode.NoContent, await GetStatusAsync("buyer", secondTokens.AccessToken));

        var signOutResponse = await PostAuthorizedAsync("api/auth/sign-out", secondTokens.AccessToken);
        Assert.Equal(HttpStatusCode.NoContent, signOutResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("buyer", secondTokens.AccessToken));
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(secondTokens.RefreshToken)).StatusCode);

        var session = await GetOnlySessionAsync(user.Id);
        Assert.Equal(SessionRevokeReasons.Logout, session.RevokeReason);
        await AssertAuditActionAsync(user.Id.ToString(), AuthenticationAuditActions.SignedIn);
        await AssertAuditActionAsync(session.Id.ToString(), AuthenticationAuditActions.SignedOut);
    }

    [Fact]
    public async Task Rotation_keeps_the_history_of_refresh_tokens()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var tokens = await SignInAsync(user.Username);

        await ReadTokensAsync(await RefreshAsync(tokens.RefreshToken));

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var refreshTokens = await dbContext.RefreshTokens
            .Where(token => token.Session.UserId == user.Id)
            .ToListAsync();

        var consumedToken = Assert.Single(refreshTokens, token => token.ConsumedAt is not null);
        var currentToken = Assert.Single(refreshTokens, token => token.ConsumedAt is null);
        Assert.Equal(consumedToken.Id, currentToken.ParentTokenId);
        Assert.Equal(RefreshTokenValue.ComputeHash(tokens.RefreshToken), consumedToken.TokenHash);
    }

    [Fact]
    public async Task Reusing_a_consumed_refresh_token_revokes_the_session()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var firstTokens = await SignInAsync(user.Username);
        var secondTokens = await ReadTokensAsync(await RefreshAsync(firstTokens.RefreshToken));

        var reuseResponse = await RefreshAsync(firstTokens.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, reuseResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(secondTokens.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("buyer", secondTokens.AccessToken));

        var session = await GetOnlySessionAsync(user.Id);
        Assert.Equal(SessionRevokeReasons.TokenReuse, session.RevokeReason);
        await AssertAuditActionAsync(session.Id.ToString(), AuthenticationAuditActions.RefreshTokenReused);
    }

    [Fact]
    public async Task Concurrent_refreshes_with_one_token_give_at_most_one_success()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var tokens = await SignInAsync(user.Username);

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => RefreshAsync(tokens.RefreshToken)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(4, responses.Count(response => response.StatusCode == HttpStatusCode.Unauthorized));
    }

    [Fact]
    public async Task Sign_out_everywhere_ends_every_session()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var webTokens = await SignInAsync(user.Username);
        var mobileTokens = await SignInAsync(user.Username, ClientTypes.Mobile);

        var response = await PostAuthorizedAsync("api/auth/sign-out-all", webTokens.AccessToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("buyer", webTokens.AccessToken));
        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("buyer", mobileTokens.AccessToken));
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(mobileTokens.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Concurrent_wrong_passwords_are_all_counted_and_lock_sign_in()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => PostSignInAsync(user.Username, "wrong")));
        var responseWithCorrectPassword = await PostSignInAsync(user.Username, TestUsers.Password);

        await AssertProblemAsync(
            responseWithCorrectPassword,
            HttpStatusCode.Unauthorized,
            "AUTH_INVALID_CREDENTIALS");
        await AssertAuditActionAsync(user.Id.ToString(), AuthenticationAuditActions.LockedOut);
    }

    [Theory]
    [InlineData(UserStatuses.Locked)]
    [InlineData(UserStatuses.Banned)]
    public async Task Locked_or_banned_user_cannot_sign_in_refresh_or_call_the_api(string status)
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var tokens = await SignInAsync(user.Username);
        await SetStatusAsync(user.Id, status);

        await AssertProblemAsync(
            await PostSignInAsync(user.Username, TestUsers.Password),
            HttpStatusCode.Forbidden,
            "AUTH_ACCOUNT_UNAVAILABLE");
        Assert.Equal(HttpStatusCode.Forbidden, (await RefreshAsync(tokens.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("buyer", tokens.AccessToken));
    }

    [Fact]
    public async Task Unknown_account_and_wrong_password_give_the_same_answer()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);

        var wrongPasswordResponse = await PostSignInAsync(user.Username, "wrong");
        var unknownAccountResponse = await PostSignInAsync("nobody_here", "wrong");

        await AssertProblemAsync(wrongPasswordResponse, HttpStatusCode.Unauthorized, "AUTH_INVALID_CREDENTIALS");
        await AssertProblemAsync(unknownAccountResponse, HttpStatusCode.Unauthorized, "AUTH_INVALID_CREDENTIALS");
    }

    [Theory]
    [InlineData(RoleNames.Buyer, "buyer")]
    [InlineData(RoleNames.Seller, "seller")]
    [InlineData(RoleNames.Admin, "admin")]
    public async Task Each_policy_accepts_only_its_own_role(string roleName, string allowedEndpoint)
    {
        var user = await TestUsers.CreateAsync(factory, roleName);
        var tokens = await SignInAsync(user.Username);

        foreach (var endpoint in new[] { "buyer", "seller", "admin" })
        {
            var expectedStatus = endpoint == allowedEndpoint ? HttpStatusCode.NoContent : HttpStatusCode.Forbidden;

            Assert.Equal(expectedStatus, await GetStatusAsync(endpoint, tokens.AccessToken));
        }
    }

    [Fact]
    public async Task Removed_role_stops_working_before_the_access_token_expires()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Admin, RoleNames.Buyer);
        var tokens = await SignInAsync(user.Username);
        Assert.Equal(HttpStatusCode.NoContent, await GetStatusAsync("admin", tokens.AccessToken));

        await RemoveRoleAsync(user.Id, RoleNames.Admin);

        Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("admin", tokens.AccessToken));

        var newTokens = await ReadTokensAsync(await RefreshAsync(tokens.RefreshToken));
        Assert.Equal(HttpStatusCode.Forbidden, await GetStatusAsync("admin", newTokens.AccessToken));
        Assert.Equal(HttpStatusCode.NoContent, await GetStatusAsync("buyer", newTokens.AccessToken));
    }

    [Fact]
    public async Task Missing_token_and_wrong_role_are_returned_as_problem_details()
    {
        var user = await TestUsers.CreateAsync(factory, RoleNames.Buyer);
        var tokens = await SignInAsync(user.Username);

        var missingTokenResponse = await client.GetAsync("test/roles/buyer");
        var wrongRoleResponse = await GetAuthorizedAsync("test/roles/admin", tokens.AccessToken);

        Assert.Equal(HttpStatusCode.Unauthorized, missingTokenResponse.StatusCode);
        Assert.Equal("application/problem+json", missingTokenResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.Forbidden, wrongRoleResponse.StatusCode);
        Assert.Equal("application/problem+json", wrongRoleResponse.Content.Headers.ContentType?.MediaType);
    }

    private async Task<AuthenticationTokensDto> SignInAsync(
        string emailOrUsername,
        string clientType = ClientTypes.Web)
    {
        return await ReadTokensAsync(await PostSignInAsync(emailOrUsername, TestUsers.Password, clientType));
    }

    private Task<HttpResponseMessage> PostSignInAsync(
        string emailOrUsername,
        string password,
        string clientType = ClientTypes.Web)
    {
        var request = new SignInRequest
        {
            EmailOrUsername = emailOrUsername,
            Password = password,
            ClientType = clientType
        };

        return client.PostAsJsonAsync("api/auth/sign-in", request);
    }

    private Task<HttpResponseMessage> RefreshAsync(string refreshToken)
    {
        return client.PostAsJsonAsync("api/auth/refresh", new RefreshTokenRequest { RefreshToken = refreshToken });
    }

    private static async Task<AuthenticationTokensDto> ReadTokensAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<AuthenticationTokensDto>();

        return Assert.IsType<AuthenticationTokensDto>(tokens);
    }

    private async Task<HttpStatusCode> GetStatusAsync(string roleEndpoint, string accessToken)
    {
        var response = await GetAuthorizedAsync($"test/roles/{roleEndpoint}", accessToken);

        return response.StatusCode;
    }

    private Task<HttpResponseMessage> GetAuthorizedAsync(string url, string accessToken)
    {
        return SendAuthorizedAsync(HttpMethod.Get, url, accessToken);
    }

    private Task<HttpResponseMessage> PostAuthorizedAsync(string url, string accessToken)
    {
        return SendAuthorizedAsync(HttpMethod.Post, url, accessToken);
    }

    private Task<HttpResponseMessage> SendAuthorizedAsync(HttpMethod method, string url, string accessToken)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        return client.SendAsync(request);
    }

    private static async Task AssertProblemAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        string expectedCode)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(expectedCode, problem.GetProperty("code").GetString());
    }

    private async Task RemoveRoleAsync(Guid userId, string roleName)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId && userRole.Role.Name == roleName)
            .ExecuteDeleteAsync();
    }

    private async Task SetStatusAsync(Guid userId, string status)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        await dbContext.Users
            .Where(user => user.Id == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(user => user.Status, status));
    }

    private async Task<UserSession> GetOnlySessionAsync(Guid userId)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        return await dbContext.UserSessions.SingleAsync(session => session.UserId == userId);
    }

    private async Task AssertAuditActionAsync(string entityId, string action)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        Assert.True(await dbContext.AuditEvents.AnyAsync(
            auditEvent => auditEvent.EntityId == entityId && auditEvent.Action == action));
    }
}
