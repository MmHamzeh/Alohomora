using Alohomora.Core.Domain.Models.DbModels;

namespace Alohomora.Core.DataAccess.Contract.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken, long>
{
    Task<List<RefreshToken>> GetActiveByUserPublicId(Guid userPublicId, bool enableTracking, CancellationToken ct);
    Task<List<RefreshToken>> GetActiveByUserId(long userId, bool enableTracking, CancellationToken ct);
    Task<RefreshToken?> FindByValueAsync(string rawRefreshToken, bool enableTracking, CancellationToken ct);
    Task RevokeByAccessTokenId(Guid accessTokenId);
    Task AddAsync(RefreshToken refreshToken);
    Task<RefreshToken?> GetByTokenAccessTokenId(string token, Guid accessTokenId, bool enableTracking);
}
