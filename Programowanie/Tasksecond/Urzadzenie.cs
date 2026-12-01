using System;
using System.Collections.Generic;
using System.Text;

namespace Tasksecond
{
    internal abstract class Urzadzenie
    {
        
        protected bool power = false;
        public Urzadzenie(bool power)
        {
            this.power = power;
        }
        public void Wlacz()
        {
            power = true;
        }
        public void Wylacz()
        {
            power = false;
        }
        public abstract void ZwiekszUstawienie();
     
        
    }
}
