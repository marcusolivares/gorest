namespace ApiFramework.Core;

public class SessionManager
{
    private string? _token;
    private DateTime _expiresAt = DateTime.MinValue;

    public TimeSpan TokenLifetime { get; set; } = TimeSpan.FromMinutes(30);

    public string? Token => IsValid ? _token : null;
    public bool IsValid => _token is not null && DateTime.UtcNow < _expiresAt;

    public void SetToken(string token, TimeSpan? lifetime = null)
    {
        _token     = token;
        _expiresAt = DateTime.UtcNow.Add(lifetime ?? TokenLifetime);
    }
}