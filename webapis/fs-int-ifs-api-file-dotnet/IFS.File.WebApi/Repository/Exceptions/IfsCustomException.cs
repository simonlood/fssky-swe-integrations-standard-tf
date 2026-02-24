namespace IFS.File.WebApi.Repository.Exceptions;

public class IfsCustomException : Exception
{
    public IfsCustomException(string name) : base($"IFS Exception {name}") { }
}
