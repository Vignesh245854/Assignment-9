using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    class Crow : Animal
    {
        public Crow()
        {
            NoOfLegs = 2;
            Color = "Black";
        }

        public override string Cry()
        {
            return "Caw";
        }

        public override void Fly()
        {
            Console.WriteLine("Crow can fly up to 100 meters");
        }

        public override void Walk()
        {
            Console.WriteLine("Crow walks with " + NoOfLegs + " legs");
        }
    }

}
