
using SearchDriver.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SearchDriver.Algoritms
{
    public class PriorityQueue
    {
        private double Distance(Point first, Point second)
        {
            int dx = first.X - second.X;
            int dy = first.Y - second.Y;

            return Math.Sqrt(dx * dx + dy * dy);
        }

        public List<Driver> FindNearestDrivers(
            List<Driver> drivers, Point orderPosition)
        {
            var queue =
                new System.Collections.Generic.PriorityQueue
                <Driver, (double distance, int id)>();

            foreach (var driver in drivers)
            {
                double distance = Distance(driver.position, orderPosition);

                queue.Enqueue(driver, (-distance, -driver.Id));

                if (queue.Count > 5)
                {
                    queue.Dequeue();
                }
            }

            var result = queue.UnorderedItems
                .Select(item => item.Element)
                .OrderBy(driver => Distance(driver.position, orderPosition))
                .ThenBy(driver => driver.Id)
                .ToList();

            return result;
        }
    }
}

