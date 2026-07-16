namespace CHIMacro.Test
{
    public class TAFEL : AbstractTest
    {
        public double ei;
        public double ef;
        public int cl;
        public double ht;
        public double v;
        public double qt;
        public int sens;
        public bool isAutosens;
        public TAFEL()
        {
            tech = "tafel";
            ei = 0;
            ef = 0;
            cl = 1;
            ht = 0;
            v = 0.01;
            qt = 2;
            sens = 6;
            isAutosens = false;
            fileName = "Run unsaved";
        }
        public TAFEL(double ei, double ef, int cl, double ht, double v, double qt, int sens, bool isAutosens, string fileName)
        {
            tech = "tafel";
            this.ei = ei;
            this.ef = ef;
            this.cl = cl;
            this.ht = ht;
            this.v = v;
            this.qt = qt;
            this.sens = sens;
            this.isAutosens = isAutosens;
            this.fileName = fileName;
        }
        public TAFEL(TAFEL gtafel)
        {
            tech = "tafel";
            ei = gtafel.ei;
            ef = gtafel.ef;
            cl = gtafel.cl;
            ht = gtafel.ht;
            v = gtafel.v;
            qt = gtafel.qt;
            sens = gtafel.sens;
            isAutosens = gtafel.isAutosens;
            fileName = gtafel.fileName;
        }
        public override void ChangeTo(AbstractTest gt)
        {
            if (gt is TAFEL gtafel)
            {
                tech = "tafel";
                ei = gtafel.ei;
                ef = gtafel.ef;
                cl = gtafel.cl;
                ht = gtafel.ht;
                v = gtafel.v;
                qt = gtafel.qt;
                sens = gtafel.sens;
                isAutosens = gtafel.isAutosens;
                fileName = gtafel.fileName;
            }
        }
        public override string AutoNaming()
        {
            return $"TAFEL_{ei}_{ef}_{v}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            string flagAuto = isAutosens ? "autosens\n\n" : "\n";
            return
                $"tech: tafel\n" +
                $"ei: {ei}\n" +
                $"ef: {ef}\n" +
                $"cl: {cl}\n" +
                $"ht: {ht}\n" +
                $"v: {v}\n" +
                $"qt: {qt}\n" +
                $"sens: 1e-{sens}\n" +
                flagAuto +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
