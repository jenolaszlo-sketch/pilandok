// Prompt-pack rendering with Pilandok.Planning.AI (Scriban engine, no model call).
// Uses ONLY the published Pilandok.Planning.AI package.

using Pilandok.Planning.AI;

var promptRoot = Path.Combine(Path.GetTempPath(), "pilandok-prompts", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(promptRoot);
try
{
    await File.WriteAllTextAsync(
        Path.Combine(promptRoot, "hello.sbn"),
        "Hello {{ name }}! This plan has {{ step_count }} step(s).");

    var engine = new ScribanPromptTemplateEngine(new FilePromptLoader(promptRoot));
    var rendered = await engine.RenderAsync(
        "hello.sbn", new { name = "Pilandok", step_count = 3 });
    Console.WriteLine($"rendered: {rendered}");

    if (!rendered.Contains("Pilandok") || !rendered.Contains("3"))
    {
        Console.Error.WriteLine("Rendered prompt does not match the model.");
        return 1;
    }

    // A template path that escapes the prompt root is refused.
    try
    {
        _ = await engine.RenderAsync("../outside.sbn", new { name = "x", step_count = 0 });
        Console.Error.WriteLine("Prompt-root escape was not refused.");
        return 1;
    }
    catch (PromptTemplateException exception)
    {
        Console.WriteLine($"escape refused: {exception.Message}");
    }

    return 0;
}
finally
{
    if (Directory.Exists(promptRoot)) Directory.Delete(promptRoot, recursive: true);
}
