namespace Alohomora.Core.Services.Contact;

public interface IRevokedTokenService
{
    Task RevokeAsync(string jti, TimeSpan remaining, CancellationToken ct = default);
    Task<bool> IsRevokedAsync(string jti, CancellationToken ct = default);
}
