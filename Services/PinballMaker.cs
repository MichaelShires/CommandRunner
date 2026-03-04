namespace CommandRunner.Services;
using CommandRunner.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class PinballMaker
{
    public static void FindPinballTimes(List<BenchmarkInstance> benchmarkInstances)
    {
        foreach (var instance in benchmarkInstances)
        {
            instance.Simpoints = new List<Simpoint>();
            string folderPath = Path.Combine("/bigtemp/jrs6qe/dotnetOutput", instance.Benchmark.ToString(), instance.Config.Name);
            
            string simpointsFile = Path.Combine(folderPath, "simpoints.out");
            string weightsFile = Path.Combine(folderPath, "weights.out");

            if (File.Exists(simpointsFile) && File.Exists(weightsFile))
            {
                // Parse the files into dictionaries: Key = Index (the 0, 1, 2...), Value = Data
                var iterations = File.ReadAllLines(simpointsFile)
                    .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    .ToDictionary(parts => parts[1], parts => int.Parse(parts[0]));

                var weights = File.ReadAllLines(weightsFile)
                    .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    .ToDictionary(parts => parts[1], parts => double.Parse(parts[0]));

                // Combine them into Simpoint objects
                foreach (var id in iterations.Keys)
                {
                    instance.Simpoints.Add(new Simpoint
                    {
                        Id = int.Parse(id), 
                        Iteration = iterations[id],
                        Weight = weights[id],
                        BenchmarkInstance = instance
                    });
                }
            }
        }        
    }
}
