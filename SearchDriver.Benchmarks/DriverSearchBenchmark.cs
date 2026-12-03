
using BenchmarkDotNet.Attributes;
using SearchDriver.Models;
using SearchDriver.Algoritms;
using System.Collections.Generic;

namespace SearchDriver.Benchmarks
{
    [MemoryDiagnoser]
    public class DriverSearchBenchmark
    {
        private List<Driver> drivers;
        private Point orderPosition;

        private BruteForce bruteForce;
        private PriorityQueue priorityQueue;
        private KDTree kdTree;

        [Params(100, 1000, 10000)]
        public int DriversCount;

        [GlobalSetup]
        public void Setup()
        {
            Random random = new Random(42);

            drivers = new List<Driver>();

            for (int i = 1; i <= DriversCount; i++)
            {
                Point position = new Point(random.Next(0, 10000),random.Next(0, 10000));

                drivers.Add(new Driver(i, position));
            }

            orderPosition = new Point(5000, 5000);

            bruteForce = new BruteForce();
            priorityQueue = new PriorityQueue();
            kdTree = new KDTree();
        }

        [Benchmark]
        public List<Driver> BruteForce()
        {
            return bruteForce.FindNearestDrivers(drivers, orderPosition);
        }

        [Benchmark]
        public List<Driver> PriorityQueue()
        {
            return priorityQueue.FindNearestDrivers(drivers, orderPosition);
        }

        [Benchmark]
        public List<Driver> KDTreeSearch()
        {
            return kdTree.FindNearestDrivers(drivers, orderPosition);
        }
    }
}

