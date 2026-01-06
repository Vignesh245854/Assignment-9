using System;
using System.Collections.Generic;
using System.Text;

namespace Hierarchy.Model
{
    abstract class Animal
    {
        public int NoOfLegs;
        public string Color;

        public abstract string Cry();
        public abstract void Fly();
        public abstract void Walk();
    }
}
