using System;
using System.Collections.Generic;
using System.Text;

namespace Tasksecond
{
    internal class Lampa : Urzadzenie
    {
        public Lampa(bool power) : base(power)
        {

        }
        protected int brightness = 25;
        public int Brightness
        {
            get { return brightness; }
        }

        public override void ZwiekszUstawienie()
        {
            if (power == true)
            {
                if (brightness < 100)
                    brightness += 25;
            }
        }
    }
}
