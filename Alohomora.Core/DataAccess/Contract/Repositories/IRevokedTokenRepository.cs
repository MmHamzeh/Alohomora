using Alohomora.Core.Domain.Models.DbModels;

namespace Alohomora.Core.DataAccess.Contract.Repositories;

public interface IRevokedTokenRepository : IAddableRepository<RevokedToken>
{
    Task<bool> IsRevokedAsync(string jti, CancellationToken ct = default);
}