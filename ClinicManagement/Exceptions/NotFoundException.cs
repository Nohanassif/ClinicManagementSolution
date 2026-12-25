namespace ClinicManagement.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound, "Not Found")
    {
    }
}
