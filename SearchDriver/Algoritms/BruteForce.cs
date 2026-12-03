using SearchDriver.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDriver.Algoritms
{
    public class BruteForce
    {
        public List<Driver> FindNearestDrivers(
           List<Driver> drivers, Point orderPosition)
        {
            //сортировка
            var sortedDrivers = drivers
                .OrderBy(driver => CalculateDistance(driver.position, orderPosition))
                .ToList();
            return sortedDrivers.Take(5).ToList();
        }

        /// <summary>
        /// Расчет расстояния 
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        private double CalculateDistance(Point first, Point second)
        {
            int dx = first.X - second.X;
            int dy = first.Y - second.Y;

            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
    

    

