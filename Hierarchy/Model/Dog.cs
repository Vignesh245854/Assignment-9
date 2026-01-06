using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    class Dog : Animal
    {
        public Dog()
        {
            NoOfLegs = 4;
            Color = "Brown";
        }

        public override string Cry()
        {
            return "Bark";
        }

        public override void Fly()
        {
            Console.WriteLine("Dog cannot fly");
        }

        public override void Walk()
        {
            Console.WriteLine("Dog walks with " + NoOfLegs + " legs");
        }
    }

}
