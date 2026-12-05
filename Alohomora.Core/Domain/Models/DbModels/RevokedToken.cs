using System;

namespace Alohomora.Core.Domain.Models.DbModels;

public class RevokedToken : IDbModel
{
    public string Jti { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime RevokedAt { get; set; }
}
