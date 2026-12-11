namespace Pilandok.Planning.AI;

public interface IPromptLoader
{
    Task<string> LoadAsync(
        string promptName,
        CancellationToken cancellationToken = default);
}
