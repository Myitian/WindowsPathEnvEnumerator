#:include WindowsPathEnvEnumerator.cs

using WindowsPathEnvEnumerator;

Console.WriteLine("* Input:");
ReadOnlySpan<char> pathValue = Console.ReadLine();
Print(pathValue, ParserMode.Simple);
Print(pathValue, ParserMode.EditorGui);
Print(pathValue, ParserMode.Cmd);

static void Print(scoped ReadOnlySpan<char> pathValue, ParserMode mode)
{
    Console.WriteLine($"* {mode}:");
    foreach (Range pathRange in new PathEnvironmentVariableEnumerator(pathValue, mode))
        Console.WriteLine(pathValue[pathRange]);
}