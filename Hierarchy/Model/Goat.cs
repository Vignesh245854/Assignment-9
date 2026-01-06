using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    class Goat : Animal
    {
        public Goat()
        {
            NoOfLegs = 4;
            Color = "Black";
        }

        public override string Cry()
        {
            return "Baa";
        }

        public override void Fly()
        {
            Console.WriteLine("Goat cannot fly");
        }

        public override void Walk()
        {
            Console.WriteLine("Goat walks with " + NoOfLegs + " legs");
        }
    }

}
