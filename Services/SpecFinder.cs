namespace CommandRunner.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommandRunner.Models;

public class SpecFinder
{

    // [CHANGE] Parameter casing updated to camelCase
    public static List<BenchmarkInstance> FindBenchmarkInstances(string specBaseDirectory, List<MainBenchmark> mainBenchmarks, List<Config> configs)
    {
        var benchmarkInstances = new List<BenchmarkInstance>();
        
        foreach(var mainBenchmark in mainBenchmarks)
        {
            // Assumes mainBenchmark.ToString() returns the exact folder name (e.g., "600.perlbench_s")
            string targetDir = Path.Combine(specBaseDirectory, "benchspec", "CPU", mainBenchmark.ToString()!, "run");
            
            // [CHANGE] Added safety check to gracefully handle missing benchmarks in the SPEC installation
            if (!Directory.Exists(targetDir))
            {
                continue; 
            }

            foreach(var config in configs)
            {
                // Dynamically determine rate vs speed for the search pattern
                string metricString = mainBenchmark.Metric == BenchmarkMetric.Rate ? "refrate" : "refspeed";
                string searchPattern = $"run_base_{metricString}_{config.Name}-m64.*";
                
                var configDirInfo = new DirectoryInfo(targetDir).GetDirectories(searchPattern);
                
                if(configDirInfo.Length > 0)
                {
                    var latestVersionDir = configDirInfo.OrderByDescending(d => d.Name).First();
                    string versionPart = latestVersionDir.Name.Split('.').Last();
                    
                    if(int.TryParse(versionPart, out int version))
                    {
                        benchmarkInstances.Add(new BenchmarkInstance
                        {
                            Benchmark = mainBenchmark,
                            Config = config,
                            Version = version
                        });
                    }
                }
            }
        }
        return benchmarkInstances;
    }
}