namespace CHIMacro.Test
{
    public class LSV : AbstractTest
    {
        public double ei;
        public double ef;
        public double v;
        public double si;
        public double qt;
        public int sens;
        public bool isAutosens;
        public LSV()
        {
            tech = "lsv";
            ei = 0;
            ef = 0;
            v = 0.1;
            si = 0.001;
            qt = 2;
            sens = 6;
            isAutosens = false;
            fileName = "Run unsaved";
        }
        public LSV(double ei, double ef, double v, double si, double qt, int sens, bool isAutosens, string fileName)
        {
            tech = "lsv";
            this.ei = ei;
            this.ef = ef;
            this.v = v;
            this.si = si;
            this.qt = qt;
            this.sens = sens;
            this.isAutosens = isAutosens;
            this.fileName = fileName;
        }
        public LSV(LSV glsv)
        {
            tech = "lsv";
            ei = glsv.ei;
            ef = glsv.ef;
            v = glsv.v;
            si = glsv.si;
            qt = glsv.qt;
            sens = glsv.sens;
            isAutosens = glsv.isAutosens;
            fileName = glsv.fileName;
        }
        public override void ChangeTo(AbstractTest gt)
        {
            if (gt is LSV glsv)
            {
                tech = "lsv";
                ei = glsv.ei;
                ef = glsv.ef;
                v = glsv.v;
                si = glsv.si;
                qt = glsv.qt;
                sens = glsv.sens;
                isAutosens = glsv.isAutosens;
                fileName = glsv.fileName;
            }
        }
        public override string AutoNaming()
        {
            return $"LSV_{ei}_{ef}_{v}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            string flagAuto = isAutosens ? "autosens\n\n" : "\n";
            return
                $"tech: lsv\n" +
                $"ei: {ei}\n" +
                $"ef: {ef}\n" +
                $"v: {v}\n" +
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
