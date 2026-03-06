using System.Net;
using ApiFramework.Core;
using Xunit;

namespace ApiFramework.Scenarios;

public class GoRestTestContext : IDisposable
{
    private const string BaseUrl     = "https://gorest.co.in/";
    private const string TokenEnvVar = "MY_APP_TOKEN";

    private readonly ApiClient _client;

    public GoRestSteps Scenarios { get; }

    public int UserId { get; set; }
    public int PostId { get; set; }
    public string PostTitle { get; set; } = string.Empty;
    public string PostBody { get; set; } = string.Empty;

    public GoRestTestContext()
    {
        var token = Environment.GetEnvironmentVariable(TokenEnvVar)
            ?? throw new InvalidOperationException(
                $"Environment variable '{TokenEnvVar}' is not set. " +
                $"Log in at https://gorest.co.in to obtain a Bearer token, then set it:\n" +
                $"  PowerShell : $env:{TokenEnvVar} = \"<token>\"\n" +
                $"  bash       : export {TokenEnvVar}=\"<token>\"");

        var session = new SessionManager();
        session.SetToken(token, lifetime: TimeSpan.FromHours(24));

        _client   = new ApiClient(BaseUrl, session);
        Scenarios = new GoRestSteps(_client);
    }

    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}

public class GoRestScenariosTests(GoRestTestContext ctx) : IClassFixture<GoRestTestContext>
{
    [Fact]
    public async Task One_CreateNewUser()
    {
        var (userId, statusCode) = await ctx.Scenarios.CreateUserAsync();

        ctx.UserId = userId;
        Assert.Equal(HttpStatusCode.Created, statusCode);
    }

    [Fact]
    public async Task Two_CreateBlogPostForNewUser()
    {
        var (post, statusCode) = await ctx.Scenarios.CreatePostAsync(ctx.UserId);

        ctx.PostId    = post.Id;
        ctx.PostTitle = post.Title;
        ctx.PostBody  = post.Body;
        Assert.Equal(HttpStatusCode.Created, statusCode);
        Assert.Equal(ctx.UserId, post.UserId);
    }

    [Fact]
    public async Task Three_ReadAndVerifyBlogPost()
    {
        var (post, statusCode) = await ctx.Scenarios.GetPostAsync(ctx.PostId);

        Assert.Equal(HttpStatusCode.OK, statusCode);
        Assert.Equal(ctx.PostId,    post.Id);
        Assert.Equal(ctx.UserId,    post.UserId);
        Assert.Equal(ctx.PostTitle, post.Title);
        Assert.Equal(ctx.PostBody,  post.Body);
    }

    [Fact]
    public async Task Four_UpdateBlogPost()
    {
        var updatedTitle = ctx.PostTitle + " [Updated]";
        var (post, statusCode) = await ctx.Scenarios.UpdatePostAsync(ctx.PostId, updatedTitle);

        Assert.Equal(HttpStatusCode.OK, statusCode);
        Assert.Equal(updatedTitle, post.Title);
    }

    [Fact]
    public async Task Five_DeleteBlogPost()
    {
        var statusCode = await ctx.Scenarios.DeletePostAsync(ctx.PostId);

        Assert.Equal(HttpStatusCode.NoContent, statusCode);
    }

    [Fact]
    public async Task Six_VerifyDeletedBlogPost()
    {
        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => ctx.Scenarios.GetPostAsync(ctx.PostId));

        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
    }


}