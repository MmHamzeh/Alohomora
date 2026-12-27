using Alohomora.Core.DataAccess.Contract.Repositories;

namespace Alohomora.Core.DataAccess.Contract;

public interface IUnitOfWork
{
    #region Repositories


    IRefreshTokenRepository RefreshTokenRepository { get; }
    IAuthOtpRepository AuthOtpRepository { get; }
    IUserRepository UserRepository { get; }
    IRoleRepository RoleRepository { get; }
    IUserRoleRepository UserRoleRepository { get; }
    IRevokedTokenRepository RevokedTokenRepository { get; }


    #endregion





    #region Methods

    Task<int> SaveChanges(CancellationToken ct = default);
    void RejectChanges();

    #endregion
}