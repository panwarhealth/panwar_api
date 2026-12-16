using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Services.JobBoard;

public class JbValidationException(string message) : RequestValidationException(message);

public class JbNoFolderException(string message) : JbValidationException(message);

public class JbNoAccessException() : Exception("No access");
