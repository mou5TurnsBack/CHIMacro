namespace CHIMacro.Test
{
    public class CP : AbstractTest
    {
        public double ic;
        public double ia;
        public double eh;
        public double el;
        public double tc;
        public double ta;
        public PN pn;
        public double si;
        public int cl;
        public Priority priority;

        public CP()
        {
            tech = "cp";
            ic = 0.001;
            ia = 0.001;
            eh = 1;
            el = -1;
            tc = 10;
            ta = 10;
            pn = PN.p;
            si = 0.01;
            cl = 1;
            priority = Priority.time;
            fileName = "Run unsaved";
        }
        public CP(double ic, double ia, double eh, double el, double tc, double ta, PN pn, double si, int cl, Priority priority, string fileName)
        {
            tech = "cp";
            this.ic = ic;
            this.ia = ia;
            this.eh = eh;
            this.el = el;
            this.tc = tc;
            this.ta = ta;
            this.pn = pn;
            this.si = si;
            this.cl = cl;
            this.priority = priority;
            this.fileName = fileName;
        }

        public CP(CP gcp)
        {
            // for deep copy
            tech = "cp";
            ic = gcp.ic;
            ia = gcp.ia;
            eh = gcp.eh;
            el = gcp.el;
            tc = gcp.tc;
            ta = gcp.ta;
            pn = gcp.pn;
            si = gcp.si;
            cl = gcp.cl;
            priority = gcp.priority;
            fileName = gcp.fileName;
        }

        public override void ChangeTo(AbstractTest gt)
        {
            if(gt is CP gcp)
            {
                tech = "cp";
                ic = gcp.ic;
                ia = gcp.ia;
                eh = gcp.eh;
                el = gcp.el;
                tc = gcp.tc;
                ta = gcp.ta;
                pn = gcp.pn;
                si = gcp.si;
                cl = gcp.cl;
                priority = gcp.priority;
                fileName = gcp.fileName;
            }
        }

        public override string AutoNaming()
        {
            if (pn == PN.p)
                return $"CP_{ic}";
            else
                return $"CP_{ia}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            string pnStr = pn == PN.p ? "p" : "n";
            string priorityStr = priority == Priority.time ? "priot\n\n" : "prioe\n\n";
            return
                $"tech: cp\n" +
                $"ic: {ic}\n" +
                $"ia: {ia}\n" +
                $"eh: {eh}\n" +
                $"el: {el}\n" +
                $"tc: {tc}\n" +
                $"ta: {ta}\n" +
                $"pn: {pnStr}\n" +
                $"si: {si}\n" +
                $"cl: {cl}\n" +
                priorityStr +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
