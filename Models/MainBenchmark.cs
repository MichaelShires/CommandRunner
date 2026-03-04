namespace CommandRunner.Models;

public enum BenchmarkType
{
    Integer,
    FloatingPoint,
}

public enum BenchmarkMetric
{
    Rate,
    Speed
}

public class MainBenchmark
{

    public int Id { get; set; }
    public required int Number { get; set; }
    public required string Name { get; set; }
    public BenchmarkType? Type { get; set; }
    public BenchmarkMetric? Metric { get; set; }

    public override string ToString()
    {
        return $"{Number}.{Name}";
    }
}
