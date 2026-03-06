using System.Text.Json.Serialization;

namespace ApiFramework.Models;

public record GoRestUser(
    [property: JsonPropertyName("id")]     int    Id,
    [property: JsonPropertyName("name")]   string Name,
    [property: JsonPropertyName("email")]  string Email,
    [property: JsonPropertyName("gender")] string Gender,
    [property: JsonPropertyName("status")] string Status
);

public record CreateGoRestUserRequest(
    [property: JsonPropertyName("name")]   string Name,
    [property: JsonPropertyName("email")]  string Email,
    [property: JsonPropertyName("gender")] string Gender,
    [property: JsonPropertyName("status")] string Status
);

public record GoRestPost(
    [property: JsonPropertyName("id")]      int    Id,
    [property: JsonPropertyName("user_id")] int    UserId,
    [property: JsonPropertyName("title")]   string Title,
    [property: JsonPropertyName("body")]    string Body
);

public record CreateGoRestPostRequest(
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("body")]  string Body
);

public record PatchGoRestPostRequest(
    [property: JsonPropertyName("title")] string Title
);