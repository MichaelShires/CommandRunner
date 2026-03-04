namespace CommandRunner.Services;
using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;

public class SimpointRunner
{
    public static void RunSimpoint()
    {
        string simpointBinary = "/u/jrs6qe/opt/SimPoint.3.2/bin/simpoint";
        string targetDir = "/bigtemp/jrs6qe/dotnetOutput";

        string[] files = Directory.GetFiles(targetDir);
        
        Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, filePath =>
        {
            string absoluteInputPath = Path.GetFullPath(filePath);
            
            // Generate absolute output paths based on the input path
            string absoluteSimpointsOut = $"{absoluteInputPath}_simpoints.out";
            string absoluteWeightsOut = $"{absoluteInputPath}_weights.out";

            string fileName = Path.GetFileName(absoluteInputPath);

            // Construct arguments with double quotes to handle any potential spaces in paths
            string arguments = $"-maxK 8 -loadFVFile \"{absoluteInputPath}\" " +
                               $"-saveSimpoints \"{absoluteSimpointsOut}\" " +
                               $"-saveSimpointWeights \"{absoluteWeightsOut}\"";
            try
            {
                Console.WriteLine($"[Started] {fileName}");
                RunProcess(simpointBinary, arguments);
                Console.WriteLine($"[Finished] {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] {fileName}: {ex.Message}");
            }
        });

        Console.WriteLine("All parallel tasks completed.");

    }

    public static void RunProcess(string binary, string args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = binary,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        using var process = Process.Start(psi);
        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        Console.WriteLine($"Output: {output}");
        Console.WriteLine($"Error: {error}");
    }
}
