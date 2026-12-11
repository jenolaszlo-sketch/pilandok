using Penghou.Baize;

namespace Pilandok.Planning.AI;

public interface IPromptBuilder<in TContext>
{
    Task<LlmRequest> BuildAsync(TContext context, CancellationToken cancellationToken = default);
}