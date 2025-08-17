using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulation
{
    /*what is encapusulation?
     * The process of binding the data and functions together into a single unit is called encapsulation.
     * or the process of defining a class by hiding its internal data members from outside the class and accessing those internal data members only through publicly exposed methods or properties with proper validation is called encapsulation.
     * how can we implement encapsulation?
     * 1)By declaring the variables as private.
     * 2)By defining one pair of public setter and getter methods or properties to access private varibles.
     * 
     */
    class employee
    {
        private int id;
        public int sid
        {
            get { return id; } 
            set {
                if (value > 0)

                { id = value; }

                else

                    Console.WriteLine("only non-negative numbers");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            employee obj = new employee();
            obj.sid = -101;
            Console.WriteLine(obj.sid);
        }
    }
}
