using BenchmarkDotNet.Running;

namespace SearchDriver.Benchmarks
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<DriverSearchBenchmark>();
        }
    }
}