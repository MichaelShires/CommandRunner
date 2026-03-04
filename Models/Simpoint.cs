namespace CommandRunner.Models;

public class Simpoint
{
    public int Id { get; set; }
    public int Iteration { get; set; }
    public double Weight { get; set; }
    public BenchmarkInstance BenchmarkInstance { get; set; }
}
