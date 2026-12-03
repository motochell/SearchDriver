
using NUnit.Framework;
using SearchDriver.Models;
using SearchDriver.Algoritms;
using System.Collections.Generic;
using System.Linq;

namespace SearchDriver.Tests
{
    public class UnitTest1
    {
        private List<Driver> GetTestDrivers()
        {
            return new List<Driver>
            {
                new Driver(1, new Point(2, 3)),
                new Driver(2, new Point(5, 5)),
                new Driver(3, new Point(1, 1)),
                new Driver(4, new Point(8, 7)),
                new Driver(5, new Point(3, 4)),
                new Driver(6, new Point(9, 9)),
                new Driver(7, new Point(4, 3)),
                new Driver(8, new Point(0, 0))
            };
        }

        [Test]
        public void ReturnFiveNearestDrivers()
        {
            List<Driver> drivers = GetTestDrivers();
            Point order = new Point(3, 3);

            BruteForce bruteForce = new BruteForce();
            PriorityQueue priorityQueue = new PriorityQueue();
            KDTree kdTree = new KDTree();

            var bruteResult = bruteForce.FindNearestDrivers(drivers, order);
            var queueResult = priorityQueue.FindNearestDrivers(drivers, order);
            var kdResult = kdTree.FindNearestDrivers(drivers, order);

            Assert.That(bruteResult.Count, Is.EqualTo(5));
            Assert.That(queueResult.Count, Is.EqualTo(5));
            Assert.That(kdResult.Count, Is.EqualTo(5));
        }

        [Test]
        public void ReturnSameNearestDrivers()
        {
       
            List<Driver> drivers = GetTestDrivers();
            Point order = new Point(3, 3);

            BruteForce bruteForce = new BruteForce();
            PriorityQueue priorityQueue = new PriorityQueue();
            KDTree kdTree = new KDTree();

            var bruteResult = bruteForce.FindNearestDrivers(drivers, order);
            var queueResult = priorityQueue.FindNearestDrivers(drivers, order);
            var kdResult = kdTree.FindNearestDrivers(drivers, order);

            var expectedIds = bruteResult.Select(d => d.Id).ToList();

            Assert.That(queueResult.Select(d => d.Id).ToList(),Is.EqualTo(expectedIds));

            Assert.That(kdResult.Select(d => d.Id).ToList(), Is.EqualTo(expectedIds));
        }

        [Test]
        public void ReturnAllDrivers_WhenLessThanFive()
        {
 
            List<Driver> drivers = GetTestDrivers().Take(3).ToList();
            Point order = new Point(3, 3);

            BruteForce bruteForce = new BruteForce();
            PriorityQueue priorityQueue = new PriorityQueue();
            KDTree kdTree = new KDTree();

            var bruteResult = bruteForce.FindNearestDrivers(drivers, order);
            var queueResult = priorityQueue.FindNearestDrivers(drivers, order);
            var kdResult = kdTree.FindNearestDrivers(drivers, order);

            Assert.That(bruteResult.Count, Is.EqualTo(3));
            Assert.That(queueResult.Count, Is.EqualTo(3));
            Assert.That(kdResult.Count, Is.EqualTo(3));
        }

        [Test]
        public void ReturnEmptyList_WhenNoDrivers()
        {
            List<Driver> drivers = new List<Driver>();
            Point order = new Point(3, 3);

            BruteForce bruteForce = new BruteForce();
            PriorityQueue priorityQueue = new PriorityQueue();
            KDTree kdTree = new KDTree();

            var bruteResult = bruteForce.FindNearestDrivers(drivers, order);
            var queueResult = priorityQueue.FindNearestDrivers(drivers, order);
            var kdResult = kdTree.FindNearestDrivers(drivers, order);

            Assert.That(bruteResult, Is.Empty);
            Assert.That(queueResult, Is.Empty);
            Assert.That(kdResult, Is.Empty);
        }
    }
}


