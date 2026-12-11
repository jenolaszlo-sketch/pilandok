// API-surface smoke for Pilandok.Planning.Durable using ONLY the published
// package. A real host wires a Zhinu engine/registry/definition-store; here we
// verify the public contract surface is present and stable.

using System.Reflection;
using Pilandok.Planning;
using Pilandok.Planning.Durable;

var host = typeof(ZhinuPlanningExecutionHost);
Console.WriteLine($"{host.FullName} : {string.Join(", ", host.GetInterfaces().Select(i => i.Name))}");

foreach (var method in host.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
             .Select(m => m.Name).Distinct().OrderBy(n => n, StringComparer.Ordinal))
{
    Console.WriteLine($"  host.{method}()");
}

foreach (var method in typeof(IPlanningExecutionHost).GetMethods().Select(m => m.Name).Distinct().OrderBy(n => n, StringComparer.Ordinal))
{
    Console.WriteLine($"  IPlanningExecutionHost.{method}()");
}

var required = new[] { "EnsureWorkflowAsync", "ExecuteRevisionAsync", "ObserveAsync", "RegisterAsync" };
var missing = required.Where(name => !host.GetMethods().Any(m => m.Name == name)).ToList();
if (host.GetInterfaces().Contains(typeof(IPlanningExecutionHost)) is false || missing.Count > 0)
{
    Console.Error.WriteLine("Expected durable-host surface missing: " + string.Join(",", missing));
    return 1;
}
return 0;
