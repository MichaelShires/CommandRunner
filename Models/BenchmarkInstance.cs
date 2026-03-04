namespace CommandRunner.Models;

public class BenchmarkInstance
{
    public int Id { get; set; }
    public required MainBenchmark Benchmark { get; set; }
    public required Config Config { get; set; }
    public List<Simpoint> Simpoints { get; set; }
    public int Version { get; set; } // like llvmShiresNotAPX-m64.0001, this would be '0001'. Specifically, this is the latest version.

    public string GetDirectory(string SpecBaseDirectory)
    {
        // Determine if this is a rate or speed benchmark directory
        string metricString = Benchmark.Metric == BenchmarkMetric.Rate ? "refrate" : "refspeed";

        return Path.Combine(
            SpecBaseDirectory, 
            "benchspec", 
            "CPU", 
            Benchmark.ToString(), // Utilizes the overridden ToString() perfectly
            "run", 
            $"run_base_{metricString}_{Config.Name}-m64.{Version:D4}"
        );
    }

    public string GetExecutableName()
    {
        return $"{Benchmark.Name}_base.{Config.Name}-m64";
    }

}
