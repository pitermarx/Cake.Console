using Cake.Core;

namespace Cake.Console.Internals;

internal class CakeConsoleArguments : ICakeArguments
{
    private readonly IDictionary<string, ICollection<string>> arguments;

    public CakeConsoleArguments(IEnumerable<string> args)
    {
        arguments = new Dictionary<string, ICollection<string>>();
        foreach (var arg in args)
        {
            // Only the first '=' separates the option name from its value.
            var pair = arg.Split('=', 2);
            var name = pair[0].TrimStart('-').ToLowerInvariant();
            if (!arguments.TryGetValue(name, out var values))
            {
                values = [];
                arguments.Add(name, values);
            }

            values.Add(pair.Length == 2 ? pair[1] : "true");
        }
    }

    public CakeConsoleArguments(
        ILookup<string, string> parsed,
        Core.Diagnostics.Verbosity verbosity
    )
    {
        arguments = parsed.ToDictionary(p => p.Key, p => (ICollection<string>)p.ToArray());
        arguments["verbosity"] = [verbosity.ToString()];
    }

    public ICollection<string> GetArguments(string name) =>
        HasArgument(name) ? arguments[name.ToLowerInvariant()] : Array.Empty<string>();

    public IDictionary<string, ICollection<string>> GetArguments() => arguments;

    public bool HasArgument(string name) => arguments.ContainsKey(name.ToLowerInvariant());
}
