using System;
using System.Collections.Generic;
using System.Text;

namespace Animals.Model
{
    public abstract class Animals : IMammals
    {
        public abstract int GetBodyTemp(string name);
    }
}
