using System;
using System.Collections.Generic;
using System.Text;

namespace Animals.Model
{
    public class MyAnimals : Animals
    {
        public int BodyTemp;

        public override int GetBodyTemp(string name)
        {
            Console.WriteLine("Animal Name: " + name);
            return BodyTemp;   
        }
    }
}
