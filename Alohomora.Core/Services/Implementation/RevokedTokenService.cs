using System;
using Alohomora.Core.DataAccess.Contract;
using Alohomora.Core.DataAccess.Contract.Repositories;
using Alohomora.Core.Domain.Models.DbModels;
using Alohomora.Core.Services.Contact;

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
        await _revokedTokenRepository.Insert(new RevokedToken
        {
            PublicId = Guid.CreateVersion7(),
            Jti = jti,
            ExpiresAt = DateTime.UtcNow.Add(remaining)
        });
        await _unitOfWork.SaveChanges(ct);
    }

    public Task<bool> IsRevokedAsync(string jti, CancellationToken ct = default) 
        =>  _revokedTokenRepository.IsRevokedAsync(jti, ct);
}