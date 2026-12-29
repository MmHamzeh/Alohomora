using System;

namespace Alohomora.Core.Domain.Models.DbModels;

public class RevokedToken : IDbModel
{
    public string Jti { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime RevokedAt { get; set; }
    
    
    public Guid PublicId { get; set; }
    public long Id { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid? ModifiedBy { get; set; }
    public bool IsDeleted { get; set; }
}
