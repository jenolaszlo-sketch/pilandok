// Codex workspace admission: the workspace must sit strictly beneath the
// approved root on the physical filesystem. Uses ONLY Pilandok.Execution.Codex.

using Pilandok.Execution.Codex;

var root = Path.Combine(Path.GetTempPath(), "pilandok-codex-example", Guid.NewGuid().ToString("N"));
var workspace = Path.Combine(root, "workspace");
var outside = Path.Combine(Path.GetTempPath(), "pilandok-codex-outside", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(workspace);
Directory.CreateDirectory(outside);
try
{
    var options = new CodexExecOptions("list the files", workspace, root, cliPath: "codex");
    Console.WriteLine($"admitted workspace : {options.WorkspaceDirectory}");
    Console.WriteLine($"approved root      : {options.ApprovedWorkspaceRoot}");
    Console.WriteLine($"identity bound     : {options.IsWorkspaceIdentityBound}, sandbox: {options.Sandbox}");

    try
    {
        _ = new CodexExecOptions("escape", outside, root, cliPath: "codex");
        Console.Error.WriteLine("An out-of-root workspace was admitted — containment broken.");
        return 1;
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine($"out-of-root workspace refused at admission: {exception.GetType().Name}");
    }

    return 0;
}
finally
{
    if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    if (Directory.Exists(outside)) Directory.Delete(outside, recursive: true);
}
