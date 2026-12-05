namespace Alohomora.Core.Options;

public class AlohomoraOptions
{
    public PasswordHasherOptions PasswordHasher { get; set; } = new()
    {
        CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3,
        IterationCount = 100_000
    };
    // ... سایر options
}