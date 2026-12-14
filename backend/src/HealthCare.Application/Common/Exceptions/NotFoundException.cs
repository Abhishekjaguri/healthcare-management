namespace HealthCare.Application.Common.Exceptions;

public class NotFoundException(string name, object key) : AppException($"{name} with id {key} was not found.", 404);
