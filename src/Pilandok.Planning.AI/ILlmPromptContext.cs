namespace Pilandok.Planning.AI;

public interface ILlmPromptContext
{
    double Temperature { get; }
    int MaxTokens { get; }
}