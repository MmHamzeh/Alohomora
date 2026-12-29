using Alohomora.Core.Domain.Models.DbModels;
using Alohomora.Core.Options;
using Alohomora.Core.Services.Contact;
using Microsoft.AspNetCore.Identity;

namespace Alohomora.Core.Services.Implementation;

public class PasswordService: IPasswordService
{
    private readonly IPasswordHasher<User> _hasher;

    public PasswordService(IOptions<AlohomoraOptions> options)
    {
        _hasher = new PasswordHasher<User>(
            Microsoft.Extensions.Options.Options.Create(options.Value.PasswordHasher));
    }

    public string Hash(string plainPassword)
        => _hasher.HashPassword(null!, plainPassword);

    public bool Verify(string plainPassword, string hashedPassword)
    {
        var result = _hasher.VerifyHashedPassword(null!, hashedPassword, plainPassword);
        return result != PasswordVerificationResult.Failed;
    }

    public bool NeedsRehash(string plainPassword, string hashedPassword)
    {
        var result = _hasher.VerifyHashedPassword(null!, hashedPassword, plainPassword);
        return result == PasswordVerificationResult.SuccessRehashNeeded;
    }
}