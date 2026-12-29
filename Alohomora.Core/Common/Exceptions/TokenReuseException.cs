namespace Alohomora.Core.Common.Exceptions;

public class TokenReuseException : Exception
{
    public TokenReuseException() : base()
    {

    }

    public TokenReuseException(string message) : base(message)
    {

    }

    public TokenReuseException(string message, Exception innerException) : base(message, innerException)
    {

    }
}