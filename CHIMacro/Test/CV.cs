namespace CHIMacro.Test
{
    public class CV : AbstractTest
    {
        public double ei;
        public double eh;
        public double el;
        public PN pn;
        public double v;
        public int cl;
        public double si;
        public double qt;
        public int sens;
        public bool isAutosens;
        public CV()
        {
            tech = "cv";
            ei = 0;
            eh = 0.5;
            el = -0.5;
            pn = PN.p;
            v = 0.1;
            cl = 2;
            si = 0.001;
            qt = 2;
            sens = 6;
            isAutosens = false;
            fileName = "Run unsaved";
        }
        public CV(double ei, double eh, double el, PN pn, double v, int cl, double si, double qt, int sens, bool isAutosens, string fileName)
        {
            tech = "cv";
            this.ei = ei;
            this.eh = eh;
            this.el = el;
            this.pn = pn;
            this.v = v;
            this.cl = cl;
            this.si = si;
            this.qt = qt;
            this.sens = sens;
            this.isAutosens = isAutosens;
            this.fileName = fileName;
        }
        public CV(CV gcv)
        {
            tech = "cv";
            ei = gcv.ei;
            eh = gcv.eh;
            el = gcv.el;
            pn = gcv.pn;
            v = gcv.v;
            cl = gcv.cl;
            si = gcv.si;
            qt = gcv.qt;
            sens = gcv.sens;
            isAutosens = gcv.isAutosens;
            fileName = gcv.fileName;
        }
        public override void ChangeTo(AbstractTest gt)
        {
            if (gt is CV gcv)
            {
                tech = "cv";
                ei = gcv.ei;
                eh = gcv.eh;
                el = gcv.el;
                pn = gcv.pn;
                v = gcv.v;
                cl = gcv.cl;
                si = gcv.si;
                qt = gcv.qt;
                sens = gcv.sens;
                isAutosens = gcv.isAutosens;
                fileName = gcv.fileName;
            }
        }
        public override string AutoNaming()
        {
            if (pn == PN.p)
                return $"CV_{el}_{eh}_{v}";
            else
                return $"CV_{eh}_{el}_{v}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            string flagAuto = isAutosens ? "autosens\n\n" : "\n";
            string flagPN = pn == PN.p ? "p" : "n";
            return
                $"tech: cv\n" +
                $"ei: {ei}\n" +
                $"eh: {eh}\n" +
                $"el: {el}\n" +
                $"pn: {flagPN}\n" +
                $"v: {v}\n" +
                $"cl: {cl}\n" +
                $"si: {si}\n" +
                $"qt: {qt}\n" +
                $"sens: 1e-{sens}\n" +
                flagAuto +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
