namespace Alohomora.Core.Services.Contact;

public interface IPasswordService
{
    string Hash(string plainPassword);
    bool Verify(string plainPassword, string hashedPassword);
    bool NeedsRehash(string plainPassword, string hashedPassword);
}