using System;
using System.Collections.Generic;
using System.Text;

namespace IMammal.Model
{
    internal class Human : IMammals
    {
        public int GetBodyTemp(string name)
        {
            Console.WriteLine("Mammal Name: " + name);
            return 37; 
        }
    }
}
