using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    class Cat : Animal
    {
        public Cat()
        {
            NoOfLegs = 4;
            Color = "White";
        }

        public override string Cry()
        {
            return "Meow";
        }

        public override void Fly()
        {
            Console.WriteLine("Cat cannot fly");
        }

        public override void Walk()
        {
            Console.WriteLine("Cat walks with " + NoOfLegs + " legs");
        }
    }

}
