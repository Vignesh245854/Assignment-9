using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    class Chicken : Animal
    {
        public Chicken()
        {
            NoOfLegs = 2;
            Color = "Brown";
        }

        public override string Cry()
        {
            return "Cluck";
        }

        public override void Fly()
        {
            Console.WriteLine("Chicken can fly up to 5 meters");
        }

        public override void Walk()
        {
            Console.WriteLine("Chicken walks with " + NoOfLegs + " legs");
        }
    }

}
