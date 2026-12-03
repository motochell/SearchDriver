using SearchDriver.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDriver.Services
{
    public class DriverManager
    {
        private readonly int width;
        private readonly int height;

        private readonly Dictionary<int, Driver> drivers = new();

        public DriverManager(int width, int height)
        {

            this.width = width;
            this.height = height;
        }

        /// <summary>
        /// добавление водителя
        /// </summary>
        /// <param name="id"></param>
        /// <param name="position"></param>
        public void AddDriver(int id, Point position)
        {
            drivers.Add(id, new Driver(id, position));
        }

        /// <summary>
        /// удаление водителя
        /// </summary>
        /// <param name="id"></param>
        public void RemoveDriver(int id)
        {
            drivers.Remove(id);
             
        }
        /// <summary>
        /// изменение координат 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newPosition"></param>
        public void UpdateDriverPosition(int id, Point newPosition)
        {
  
            drivers.TryGetValue(id, out Driver? driver);
           
            driver.position = newPosition;
        }

        /// <summary>
        ///  занятость клетки
        /// </summary>
        /// <param name="position"></param>
        /// <param name="excludedDriverId"></param>
        /// <returns></returns>
        public bool IsPositionOccupied(Point position, int? excludedDriverId = null)
        {
            return drivers.Values.Any(driver =>driver.Id != excludedDriverId &&
                driver.position.X == position.X &&
                driver.position.Y == position.Y);
        }

        
        /// <summary>
        ///  все водители
        /// </summary>
        /// <returns></returns>
        public IReadOnlyCollection<Driver> GetAllDrivers()
        {
            return drivers.Values.ToList().AsReadOnly();
        }
    }
}
    