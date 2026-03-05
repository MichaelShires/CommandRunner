namespace CommandRunner.Services;

using CommandRunner.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.ComponentModel;

public class SpecRunner
{
    public static string SdePath { get; set; } = "/u/jrs6qe/opt/sde/sde64";
    public static string OutputBaseDir { get; set; } = "/bigtemp/jrs6qe/dotnetOutput";

    public static SpecCommandData ExtractSpecCommand(BenchmarkInstance instance, string specBaseDirectory)
    {
        string specinvokePath = Path.Combine(specBaseDirectory, "bin", "specinvoke");
        string cmdFilePath = Path.Combine(instance.GetDirectory(specBaseDirectory), "speccmds.cmd");

        var psi = new ProcessStartInfo
        {
            FileName = specinvokePath,
            Arguments = $"-nn {cmdFilePath}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        
        using var process = Process.Start(psi);
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        var data = new SpecCommandData();
        var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        int targetMatch = cmdFilePath.Contains("x264") ? 3 : 1;
        int matchCount = 0;
        
        foreach (var line in lines)
        {
            string trimmed = line.Trim();
            if (trimmed.StartsWith("../") || trimmed.StartsWith(SdePath))
            {
                matchCount++;
                if (matchCount == targetMatch) 
                {
                    if (trimmed.Contains(" -- ")) 
                        trimmed = trimmed.Split(" -- ").Last().Trim();
                
                    data.RawCommand = trimmed;
                    break;
                }
                continue;
            }
            data.Exports.Add(trimmed);
        }
        return data;
    }

      private static void SubmitSlurmJob(string scriptBody, string runDir, string scriptName, string jobName)
    {
        var sb = new StringBuilder();
        sb.AppendLine("#!/bin/bash");
        sb.AppendLine($"#SBATCH --job-name={jobName}");
        sb.AppendLine($"#SBATCH --output={runDir}/slurm_{scriptName}_%j.out");
        sb.AppendLine($"#SBATCH --error={runDir}/slurm_{scriptName}_%j.err");
        sb.AppendLine("#SBATCH --nodes=1");
        sb.AppendLine("#SBATCH --ntasks=1");
        sb.AppendLine("#SBATCH --cpus-per-task=1");
        sb.AppendLine("#SBATCH --mem=64G"); 
        sb.AppendLine("#SBATCH --time=4-00:00:00"); 
        sb.AppendLine("#SBATCH --partition=cpu"); 
        sb.AppendLine();
        sb.AppendLine($"cd {runDir}");
        sb.AppendLine();
        sb.Append(scriptBody);

        string slurmFile = Path.Combine(runDir, scriptName);
        File.WriteAllText(slurmFile, sb.ToString());

        var psi = new ProcessStartInfo
        {
            FileName = "sbatch", 
            Arguments = slurmFile,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = runDir
        };

        using var process = Process.Start(psi);
        if (process == null) 
        {
            Console.WriteLine($"Failed to start sbatch process for {jobName}");
            return; 
        }

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            Console.WriteLine($"Error submitting {jobName}: {error}");
        }
        else
        {
            Console.WriteLine($"Submitted job for {jobName}: {output.Trim()}");
        }
    }

    public static void ProfileSubmitSlurmJob(BenchmarkInstance instance, SpecCommandData commandData, string specBaseDirectory)
    {
        string runDir = instance.GetDirectory(specBaseDirectory);
        string jobName = $"{instance.Benchmark.ToString()}_{instance.Config.Name}";
        string profileOutputFile = Path.Combine(OutputBaseDir, $"{jobName}.bbprofile");
        string scriptName = $"submit_{instance.Config.Name}.sh";

        string fullSdeCommand = $"{SdePath} -future -bbprofile -slice_size 100000000 -o {profileOutputFile} -- {commandData.RawCommand}";

        var sb = new StringBuilder();
        foreach(var export in commandData.Exports)
        {
            sb.AppendLine(export);
        }
        sb.AppendLine($"echo \"Starting SDE profile for {jobName} at $(date)\"");
        sb.AppendLine(fullSdeCommand);
        sb.AppendLine($"echo \"Finished SDE profile at $(date)\"");

        SubmitSlurmJob(sb.ToString(), runDir, scriptName, jobName);
    }

    // [CHANGE] Refactored to strip out duplicate SBATCH code and use the unified SubmitSlurmJob method.
    public static void PinballSubmitSlurmJobs(BenchmarkInstance instance, SpecCommandData commandData, string specBaseDirectory)
    {
        var sliceSize = 100000000;
        string runDir = instance.GetDirectory(specBaseDirectory);
        
        string pinballFolder = Path.Combine(OutputBaseDir, instance.Benchmark.ToString(), instance.Config.Name, "pinballs");
        Directory.CreateDirectory(pinballFolder);

        var orderedSimpoints = instance.Simpoints.OrderBy(s => s.Iteration).ToList();

        foreach (var sp in orderedSimpoints)
        {
            string iterationSuffix = $"it{sp.Iteration}";
            string jobName = $"{instance.Benchmark}_{instance.Config.Name}_{iterationSuffix}";
            string pinballPrefix = Path.Combine(pinballFolder, $"region_{iterationSuffix}");
            string scriptName = $"submit_pinball_{instance.Config.Name}_{iterationSuffix}.sh";

            string controlString = $"start:icount:{(long)sp.Iteration * sliceSize},stop:icount:{(long)sliceSize}";
            string fullSdeCommand = $"{SdePath} -future -log -log:basename {pinballPrefix} -control {controlString} -- {commandData.RawCommand}";

            var sb = new StringBuilder();
            foreach(var export in commandData.Exports)
            {
                sb.AppendLine(export);
            }
            sb.AppendLine($"echo \"Starting SDE profile for {jobName} at $(date)\"");
            sb.AppendLine(fullSdeCommand);
            sb.AppendLine($"echo \"Finished SDE profile at $(date)\"");

            SubmitSlurmJob(sb.ToString(), runDir, scriptName, jobName);
        }
    }

    public static void GenerateWholePinballs(string specBaseDirectory, List<BenchmarkInstance> benchmarkInstances, string outputDir)
    {
        foreach (var instance in benchmarkInstances)
        {
            try
            {    
                // [CHANGE] Fixed variable casing (specBaseDirectory instead of SpecBaseDirectory)
                var specCommandData = ExtractSpecCommand(instance, specBaseDirectory);
                
                if (string.IsNullOrEmpty(specCommandData.RawCommand))
                {
                    Console.WriteLine($"Warning: Could not find raw command for {instance.Benchmark}");
                    continue;
                }

                //Console.WriteLine($"Extracted spec command for {instance.Benchmark}: {specCommandData.RawCommand}");
                
                // [CHANGE] Fixed incorrect method call and parameter count. Now calls submitWholePinballJob.
                submitWholePinballJob(instance, specCommandData, specBaseDirectory, outputDir);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {instance.Benchmark}: {ex.Message}");
            }
        }
        Console.WriteLine($"Extracted {benchmarkInstances.Count.ToString()} spec commands.");
    }

    public static void submitWholePinballJob(BenchmarkInstance instance, SpecCommandData specCommandData, string specBaseDirectory, string outputDir)
    {
        var sb = new StringBuilder();
        foreach (var line in specCommandData.Exports)
        {
            sb.AppendLine(line);
        }

        // [NEW] Explicitly create the directory for this specific benchmark and config
        string instanceOutputDir = Path.Combine(outputDir, instance.Benchmark.ToString(), instance.Config.Name);
        Directory.CreateDirectory(instanceOutputDir);

        // Now safely append the basename
        string pinballPrefix = Path.Combine(instanceOutputDir, "wpb");

        string sdeCommand = $"{SdePath} -future -log -log:basename {pinballPrefix} -- {specCommandData.RawCommand}";
        sb.AppendLine(sdeCommand);
        
        var runDir = instance.GetDirectory(specBaseDirectory);
        
        SubmitSlurmJob(sb.ToString(), runDir, $"submit_wpb_{instance.Benchmark}.sh", $"{instance.Benchmark}_{instance.Config.Name}_wpb"); 
    }
}