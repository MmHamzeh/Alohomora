using Alohomora.Core.Common.Exceptions;
using Alohomora.Core.Common.Providers;
using Alohomora.Core.DataAccess.Contract;
using Alohomora.Core.DataAccess.Contract.Repositories;
using Alohomora.Core.Domain.Models.DbModels;
using Alohomora.Core.Domain.Models.DtoModels;
using Alohomora.Core.Services.Contact;

namespace Alohomora.Core.Services.Implementation;

public class TokenService : ITokenService
{
    #region Fields and Ctor

    private readonly TokenHelper _tokenHelper;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly ApplicationTimeProvider _timeProvider;

    internal TokenService(TokenHelper tokenHelper, IUnitOfWork unitOfWork, ApplicationTimeProvider timeProvider)
    {
        _tokenHelper = tokenHelper;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;

        _roleRepository = unitOfWork.RoleRepository;
        _refreshTokenRepository = unitOfWork.RefreshTokenRepository;
        _userRepository = unitOfWork.UserRepository;
    }

    #endregion

    public async Task<CreateTokenResult> GenerateTokensAsync(User user, bool rememberMe = false)
    {
        var roles = await _roleRepository.GetUserRolesName(user.Id);
        var accessTokenJwt = _tokenHelper.CreateAccessToken(user.PublicId, roles);

        var accessTokenId = _tokenHelper.GetAccessTokenId(accessTokenJwt);

        var refreshToken = _tokenHelper.CreateRefreshToken(user.Id, accessTokenId.Value, _timeProvider, rememberMe);

        await _refreshTokenRepository.AddAsync(refreshToken);
        _ = await _unitOfWork.SaveChanges();

        var accessToken = _tokenHelper.WriteToken(accessTokenJwt);

        return new CreateTokenResult()
        {
            AccessToken = accessToken, AccessTokenId = accessTokenId.Value, RefreshToken = refreshToken.Token
        };
    }

    public async Task<CreateTokenResult> RefreshTokensAsync(string accessToken, string refreshToken, CancellationToken ct)
    {
        var accessTokenId = _tokenHelper.GetAccessTokenId(accessToken);

        // اعتبارسنجی توکن بازنشانی
        var oldRefreshToken = await _refreshTokenRepository.GetByTokenAccessTokenId(refreshToken, accessTokenId.Value, enableTracking: true);

        if (oldRefreshToken == null || oldRefreshToken.IsRevoked || oldRefreshToken.Expires < _timeProvider.GetDateTime())
            throw new SecurityTokenException("Invalid refresh token");

        // علامت‌گذاری به عنوان Revoked
        oldRefreshToken.IsRevoked = true;
        await _unitOfWork.SaveChanges(ct);

        var user = await _userRepository.GetByIdAsync(oldRefreshToken.UserId, enableTracking: false, ct);

        if (user is null)
            throw new SecurityTokenException("user is null");

        return await GenerateTokensAsync(user, oldRefreshToken.RememberMe);
    }

    public async Task<TokenPair> RotateAsync(string rawRefreshToken, CancellationToken ct = default)
    {
        var existing = await _refreshTokenRepository.FindByValueAsync(rawRefreshToken, enableTracking: true, ct)
            ?? throw new InvalidTokenException("Refresh token not found.");

        if (existing.Expires > _timeProvider.GetDateTime() &&  !existing.IsRevoked)
        {
            // توکن revoke‌شده دوباره مصرف شده → حمله احتمالی
            await RevokeUserFamilyAsync(existing.UserId, ct);
            throw new TokenReuseException("Revoked token reuse detected. All sessions terminated.");
        }

        // revoke قدیمی
        existing.RevokedAt = DateTime.UtcNow;

        // توکن جدید
        var newRefreshToken = _tokenHelper.
            CreateRefreshToken(existing.UserId, existing.AccessTokenId, _timeProvider, existing.RememberMe);

        existing.ReplacedByTokenPublicId = newRefreshToken.PublicId;

        await _refreshTokenRepository.AddAsync(newRefreshToken);
        await _unitOfWork.SaveChanges(ct);

        var roles = await _roleRepository.GetUserRolesName(existing.UserId);

        // access token برای JTI در blacklist
        var accessToken = _tokenHelper.CreateAccessToken(existing.User.PublicId, roles);
        return new TokenPair(accessToken, newRefreshToken);
    }

    private async Task RevokeUserFamilyAsync(long userId, CancellationToken ct)
    {
        var tokens = await _refreshTokenRepository.GetActiveByUserId(userId, enableTracking: true, ct);
        foreach (var token in tokens)
            token.RevokedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChanges(ct);
    }

    
}

public class TokenPair(JwtSecurityToken accessToken, RefreshToken refreshToken)
{
    public JwtSecurityToken AccessToken { get; private set; } = accessToken;
    public RefreshToken RefreshToken { get; private set; } = refreshToken;
}
