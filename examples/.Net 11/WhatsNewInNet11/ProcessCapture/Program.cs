using System.Diagnostics;

// Supply arguments separately so the process runs without a shell.
string[] arguments = args.Length == 0 ? ["--version"] : args;

#if NET10_0
var startInfo = new ProcessStartInfo("dotnet")
{
    UseShellExecute = false,
    RedirectStandardOutput = true,
    RedirectStandardError = true
};
foreach (var argument in arguments)
    startInfo.ArgumentList.Add(argument);

using var process = Process.Start(startInfo)
    ?? throw new InvalidOperationException("Could not start dotnet.");

// Drain both pipes concurrently so a full buffer cannot block the child process.
var outputTask = process.StandardOutput.ReadToEndAsync();
var errorTask = process.StandardError.ReadToEndAsync();
await process.WaitForExitAsync();

var output = await outputTask;
var error = await errorTask;
var exitCode = process.ExitCode;
#else
// .NET 11 handles redirection, concurrent reads and process completion.
var result = await Process.RunAndCaptureTextAsync("dotnet", arguments);
var output = result.StandardOutput;
var error = result.StandardError;
var exitCode = result.ExitStatus.ExitCode;
#endif

Console.Write(output);
Console.Error.Write(error);
Console.WriteLine($"Exit code: {exitCode}");
return exitCode;
