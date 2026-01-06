using System;
using System.Collections.Generic;
using System.Text;

namespace Animal3.Model
{
    public class Dog : Animals
    {
        public override void SaySomething()
        {
            Console.WriteLine("Dogs Say Bow Wow");
        }
    }
}
