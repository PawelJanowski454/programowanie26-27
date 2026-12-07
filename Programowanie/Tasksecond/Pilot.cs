namespace Tasksecond
{
    internal class Pilot
    {
        private Urzadzenie urzadzenie1;

        public Pilot(Urzadzenie urzadzenie1)
        {
            this.urzadzenie1 = urzadzenie1;
        }

        public void WybierzUrzadzenie(Urzadzenie u)
        {
            urzadzenie1 = u;
        }

        public void Wlacz()
        {
            urzadzenie1.Wlacz();
        }

        public void Wylacz()
        {
            urzadzenie1.Wylacz();
        }

        public void Zwieksz()
        {
            urzadzenie1.ZwiekszUstawienie();
        }
    }
}
