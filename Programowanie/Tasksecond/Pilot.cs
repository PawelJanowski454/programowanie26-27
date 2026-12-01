using System;
using System.Collections.Generic;
using System.Text;

namespace Tasksecond
{
    internal class Pilot : Urzadzenie
    {
        public Urzadzenie urzadzenie1;
        

        public Pilot(Urzadzenie urzadzenie1, bool power) : base(power)
        {
            this.urzadzenie1 = urzadzenie1;
        }
        public override void ZwiekszUstawienie()
        {
            urzadzenie1.ZwiekszUstawienie();
        }
        
        public void WybierzUrzadzenie(Urzadzenie u)
        {
            urzadzenie1 = u;
        }

    }
}
