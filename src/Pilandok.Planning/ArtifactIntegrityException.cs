namespace Pilandok.Planning;

public sealed class ArtifactIntegrityException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);
