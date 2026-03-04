namespace CommandRunner.Services;

using System.Collections.Generic;
using CommandRunner.Models;

public class SpecSetup
{
    // [CHANGE] No logic changes needed. Formatted collection expression for standard readability.
    public static List<MainBenchmark> SetupMainBenchmarks()
    {
        return
        [
            new MainBenchmark { Number = 600, Name = "perlbench_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 602, Name = "gcc_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 605, Name = "mcf_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 620, Name = "omnetpp_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 623, Name = "xalancbmk_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 625, Name = "x264_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 631, Name = "deepsjeng_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 641, Name = "leela_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 648, Name = "exchange2_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 657, Name = "xz_s", Type = BenchmarkType.Integer, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 603, Name = "bwaves_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 607, Name = "cactuBSSN_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 619, Name = "lbm_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 621, Name = "wrf_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 627, Name = "cam4_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 628, Name = "pop2_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 638, Name = "imagick_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 644, Name = "nab_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 649, Name = "fotonik3d_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed },
            new MainBenchmark { Number = 654, Name = "roms_s", Type = BenchmarkType.FloatingPoint, Metric = BenchmarkMetric.Speed }
        ];
    }
}