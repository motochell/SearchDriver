using SearchDriver.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDriver.Algoritms
{
    public class KDTree
    {
        /// <summary>
        /// Узел 
        /// </summary>
        private class Node
        {
            public Driver Driver;
            public Node? Left;
            public Node? Right;
            public int Axis;

            public Node(Driver driver, int axis)
            {
                Driver = driver;
                Axis = axis;
            }
        }

        private Node? BuildTree(List<Driver> drivers, int depth)
        {
            if (drivers.Count == 0)
                return null;

     
            int axis = depth % 2;
            List<Driver> sortedDrivers;

            if (axis == 0)
            {
                sortedDrivers = drivers.OrderBy(d => d.position.X).ToList();
            }
            else
            {
                sortedDrivers = drivers.OrderBy(d => d.position.Y).ToList();
            }

            int middle = sortedDrivers.Count / 2;
            Node node = new Node(sortedDrivers[middle], axis);
            node.Left = BuildTree(sortedDrivers.Take(middle).ToList(), depth + 1);
            node.Right = BuildTree(
                sortedDrivers.Skip(middle + 1).ToList(), depth + 1);
            return node;
        }

  
        private long Distance(Point first, Point second)
        {
            long dx = first.X - second.X;
            long dy = first.Y - second.Y;

            return dx * dx + dy * dy;
        }

        public List<Driver> FindNearestDrivers(List<Driver> drivers, Point orderPosition)
        {
            Node? root = BuildTree(drivers, 0);

            List<(Driver driver, long distance)> result = new();

            SearchTree(root, orderPosition, result);

            return result.Select(x => x.driver).ToList();
        }

        private void SearchTree(Node? node,Point orderPosition,List<(Driver driver, long distance)> result)
        {
            if (node == null)
                return;

            long distance = Distance(node.Driver.position, orderPosition);

            result.Add((node.Driver, distance));

        
            result.Sort((a, b) =>
            {
                int comparison = a.distance.CompareTo(b.distance);

                if (comparison == 0)
                    return a.driver.Id.CompareTo(b.driver.Id);

                return comparison;
            });

          
            if (result.Count > 5)
            {
                result.RemoveAt(result.Count - 1);
            }
                

            
            long difference;
            Node? near;
            Node? far;

            if (node.Axis == 0)
            {
                difference = orderPosition.X - node.Driver.position.X;
            }
            else
            {
                difference = orderPosition.Y - node.Driver.position.Y;
            }

            near = difference < 0 ? node.Left : node.Right;
            far = difference < 0 ? node.Right : node.Left;

            SearchTree(near, orderPosition, result);

            if (result.Count < 5 ||
                difference * difference <= result[4].distance)
            {
                SearchTree(far, orderPosition, result);
            }
        }
    }
}


    

