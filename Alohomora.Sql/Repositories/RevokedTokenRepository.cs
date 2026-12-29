namespace Alohomora.Sql.Repositories;

internal class RevokedTokenRepository : IRevokedTokenRepository
{
    #region Fields and Ctor

    private readonly DatabaseContext _dbContext;
    
    internal RevokedTokenRepository(DatabaseContext? dbContext = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));        
    }

    #endregion

    public async Task<RevokedToken> Insert(RevokedToken entity)
    {
        await _dbContext.RevokedTokens.AddAsync(entity);
        return entity;
    }

    public async Task<bool> IsRevokedAsync(string jti, CancellationToken ct = default)
    {
        return await _dbContext.RevokedTokens
           .AnyAsync(r => r.Jti == jti && r.ExpiresAt > DateTime.UtcNow, ct);
    }

}