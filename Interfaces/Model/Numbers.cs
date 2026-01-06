using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Model
{
    public class Numbers : Ifirst,Isecond
    {
        public void Display()
        {
            Console.WriteLine("Display from IFirst");
        }
        public void GetValue()
        {
            Console.WriteLine("GetValue method");
        }

        public void Demo()
        {
            Console.WriteLine("Demo method");
        }
    }
}
