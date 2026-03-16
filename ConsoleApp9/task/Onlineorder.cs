using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.task
{
    internal class Onlineorder:order
    {
        public double distance;
        public Onlineorder(int id, string name, double price,int count, double distance):base( id, name, count,price)
        {
            this.distance = distance;
        }
    }
}
