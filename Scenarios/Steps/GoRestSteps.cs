using System.Net;
using ApiFramework.Core;
using ApiFramework.Models;
using Bogus;

namespace ApiFramework.Scenarios;

public class GoRestSteps(ApiClient client)
{
    private const string BasePath = "public/v2/users";

    public async Task<(int Id, HttpStatusCode StatusCode)> CreateUserAsync()
    {
        var faker  = new Faker();
        var gender = faker.PickRandom("male", "female");
        var newUser = new CreateGoRestUserRequest(
            Name:   faker.Name.FullName(),
            Email:  faker.Internet.Email(),
            Gender: gender,
            Status: "active");

        var (created, statusCode) = await client.PostWithStatusAsync<CreateGoRestUserRequest, GoRestUser>(BasePath, newUser);

        return (created.Id, statusCode);
    }

    public async Task<(GoRestPost Post, HttpStatusCode StatusCode)> CreatePostAsync(int userId)
    {
        var faker   = new Faker();
        var newPost = new CreateGoRestPostRequest(
            Title: faker.Lorem.Sentence(),
            Body:  faker.Lorem.Paragraph());

        var (created, statusCode) = await client.PostWithStatusAsync<CreateGoRestPostRequest, GoRestPost>(
            $"{BasePath}/{userId}/posts", newPost);

        return (created, statusCode);
    }

    public async Task<(GoRestPost Post, HttpStatusCode StatusCode)> GetPostAsync(int postId)
    {
        var (post, statusCode) = await client.GetWithStatusAsync<GoRestPost>($"public/v2/posts/{postId}");

        return (post, statusCode);
    }

    public async Task<(GoRestPost Post, HttpStatusCode StatusCode)> UpdatePostAsync(int postId, string updatedTitle)
    {
        var patch = new PatchGoRestPostRequest(Title: updatedTitle);

        var (updated, statusCode) = await client.PatchWithStatusAsync<PatchGoRestPostRequest, GoRestPost>(
            $"public/v2/posts/{postId}", patch);

        return (updated, statusCode);
    }

    public async Task<HttpStatusCode> DeletePostAsync(int postId)
    {
        var statusCode = await client.DeleteAsync($"public/v2/posts/{postId}");

        return statusCode;
    }

}
