namespace CHIMacro.Test
{
    public class IMP : AbstractTest
    {
        public double ei;
        public double fl;
        public double fh;
        public double amp;
        public double qt;
        public int sens;
        public bool isImpAutosens;
        public IMP()
        {
            tech = "imp";
            ei = 0;
            fl = 0.01;
            fh = 10000;
            amp = 0.005;
            qt = 2;
            sens = 6;
            isImpAutosens = true;
            fileName = "Run unsaved";
        }
        public IMP(double ei, double fl, double fh, double amp, double qt, int sens, bool isImpAutosens, string fileName)
        {
            tech = "imp";
            this.ei = ei;
            this.fl = fl;
            this.fh = fh;
            this.amp = amp;
            this.qt = qt;
            this.sens = sens;
            this.isImpAutosens = isImpAutosens;
            this.fileName = fileName;
        }
        public IMP(IMP gimp)
        {
            tech = "imp";
            ei = gimp.ei;
            fl = gimp.fl;
            fh = gimp.fh;
            amp = gimp.amp;
            qt = gimp.qt;
            sens = gimp.sens;
            isImpAutosens = gimp.isImpAutosens;
            fileName = gimp.fileName;
        }
        public override void ChangeTo(AbstractTest gt)
        {
            if (gt is IMP gimp)
            {
                tech = "imp";
                ei = gimp.ei;
                fl = gimp.fl;
                fh = gimp.fh;
                amp = gimp.amp;
                qt = gimp.qt;
                sens = gimp.sens;
                isImpAutosens = gimp.isImpAutosens;
                fileName = gimp.fileName;
            }
        }
        public override string AutoNaming()
        {
            return $"IMP_{ei}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            string flagAuto = isImpAutosens ? "impautosens\n\n" : "\n";
            return
                $"tech: imp\n" +
                $"ei: {ei}\n" +
                $"fl: {fl}\n" +
                $"fh: {fh}\n" +
                $"amp: {amp}\n" +
                $"qt: {qt}\n" +
                $"sens: 1e-{sens}\n" +
                flagAuto +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
