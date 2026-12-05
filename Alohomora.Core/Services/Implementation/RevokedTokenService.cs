using System;

namespace Alohomora.Core.Services.Implementation;

public class RevokedTokenService : IRevokedTokenService
{
    #region Fields and Ctor

    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IRevokedTokenRepository _revokedTokenRepository;

    internal RevokedTokenService(IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;

        _revokedTokenRepository = unitOfWork.RevokedTokenRepository;
    }

    #endregion

    public async Task RevokeAsync(string jti, TimeSpan remaining, CancellationToken ct = default)
    {
        _revokedTokenRepository.Add(new RevokedToken
        {
            Id = Guid.NewGuid(),
            Jti = jti,
            ExpiresAt = DateTime.UtcNow.Add(remaining)
        });
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public Task<bool> IsRevokedAsync(string jti, CancellationToken ct = default) 
        =>  _revokedTokenRepository.IsRevokedAsync(jti, ct);
}