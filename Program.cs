using CommandRunner.Data;
using CommandRunner.Models;
using CommandRunner.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Spectre.Console;

namespace CommandRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            var specBaseDirectory = Path.Combine("/", "p", "csd", "SPEC2017");
            var outputDir = Path.Combine("/", "bigtemp", "jrs6qe", "dotnetOutput2");
            
            SpecRunner.SdePath = "/u/jrs6qe/opt/sde/sde64";
            SpecRunner.OutputBaseDir = outputDir;

            var configs = new List<Config>
            {
                new Config { Name = "llvmShiresNotAPX" },
                new Config { Name = "llvmShiresYesAPX" },
            };
            var mainBenchmarks = SpecSetup.SetupMainBenchmarks();

            Console.WriteLine($"Looking for benchmarks in {specBaseDirectory}...");
            var benchmarkInstances = SpecFinder.FindBenchmarkInstances(specBaseDirectory, mainBenchmarks, configs);

            bool shouldProceed = ValidateFoundBenchmarks(benchmarkInstances, mainBenchmarks, configs);
            if (!shouldProceed)
            {
                Console.WriteLine("Exiting without submitting jobs.");
                return;
            }

            Console.WriteLine("\nSearching for existing whole pinballs (wpb)...");
            
            var missingInstances = GetInstancesMissingWholePinballs(benchmarkInstances, outputDir);

            if (missingInstances.Count == 0)
            {
                Console.WriteLine("\nAll whole pinballs already exist. No jobs to submit.");
                return;
            }

            Console.WriteLine($"\nProceeding to submit {missingInstances.Count} missing whole pinball jobs.");

            SpecRunner.GenerateWholePinballs(specBaseDirectory, missingInstances, outputDir);
            //PinballMaker.FindPinballTimes(validInstances); 
        }

        // --- Helper Methods to Keep Main Clean ---

        // [CHANGE] Extracted missing benchmark logic for better encapsulation.
        private static bool ValidateFoundBenchmarks(List<BenchmarkInstance> foundInstances, List<MainBenchmark> mainBenchmarks, List<Config> configs)
        {
            int expectedTotal = configs.Count * mainBenchmarks.Count;
            var missingInstances = new List<(string ConfigName, string BenchmarkName)>();

            foreach (var config in configs)
            {
                foreach (var benchmark in mainBenchmarks)
                {
                    bool isFound = foundInstances.Any(instance => 
                        instance.Config.Name == config.Name && 
                        instance.Benchmark.Name == benchmark.Name); 

                    if (!isFound)
                    {
                        missingInstances.Add((config.Name, $"{benchmark.Number}.{benchmark.Name}"));
                    }
                }
            }

            if (missingInstances.Count == 0)
            {
                Console.WriteLine($"All {expectedTotal} benchmark instances found!");
                return true;
            }

            Console.WriteLine($"\n[WARNING] {foundInstances.Count} of {expectedTotal} benchmarks found. Missing:");
            foreach (var missing in missingInstances)
            {
                Console.WriteLine($"  - Config: {missing.ConfigName} | Benchmark: {missing.BenchmarkName}");
            }
            
            var answer = AnsiConsole.Ask<string>("\nDo you want to proceed with submitting jobs for ONLY the found benchmark instances? (y/n)");
            return answer.Equals("y", StringComparison.OrdinalIgnoreCase);
        }

        // --- Helper Methods to Keep Main Clean ---
        private static List<BenchmarkInstance> GetInstancesMissingWholePinballs(List<BenchmarkInstance> instances, string outputDir)
        {
            var missingInstances = new List<BenchmarkInstance>();

            foreach (var instance in instances)
            {
                var instancePath = Path.Combine(outputDir, instance.Benchmark.ToString(), instance.Config.Name);
                
                // Check if the directory exists AND if it contains any files containing "wpb".
                var dir = new DirectoryInfo(instancePath);
                if (!dir.Exists || !dir.EnumerateFiles("*wpb*").Any())
                {
                    Console.WriteLine($"[MISSING] No whole pinball found for {instance.Benchmark.Name} [{instance.Config.Name}]");
                    missingInstances.Add(instance);
                }
                else
                {
                    Console.WriteLine($"[FOUND] Whole pinball exists for {instance.Benchmark.Name} [{instance.Config.Name}]");
                }
            }

            return missingInstances;
        }
    }
}