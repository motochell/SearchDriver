using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchDriver.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public Point position { get; set; }

        public Driver(int id,Point p) 
        {
            Id = id;
            position = p;        
        }
    }
}
