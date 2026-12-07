using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Tasksecond
{
    internal class Wentylator : Urzadzenie
    {
        public Wentylator(bool power) : base(power)
        {

        }
        protected int level = 1;
        public int Level
        {
            get { return level; }
        }
        public override void ZwiekszUstawienie()
        {
            if (power == true)
            {
                if (level < 3)
                    level += 1;
            }
        }
    }
}
