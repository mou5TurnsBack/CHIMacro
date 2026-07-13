namespace CHIMacro.Test
{
    public class IT : AbstractTest
    {
        public double ei;
        public double si;
        public double st;
        public double qt;
        public int sens;
        public static int countIT = 0;
        public IT()
        {
            countIT++;
            tech = "i-t";
            ei = 0;
            si = 0.1;
            st = 100;
            qt = 2;
            sens = 6;
            fileName = "Run unsaved";
        }
        public IT(double ei, double si, double st, double qt, int sens, string fileName)
        {
            countIT++;
            tech = "i-t";
            this.ei = ei;
            this.si = si;
            this.st = st;
            this.qt = qt;
            this.sens = sens;
            this.fileName = fileName;
        }
        public override string AutoNaming()
        {
            return $"it_{ei}_{countIT}";
        }
        public override string ToString()
        {
            return AutoNaming();
        }
        public override string GetCommand()
        {
            return
                $"tech: i-t\n" +
                $"ei: {ei}\n" +
                $"si: {si}\n" +
                $"st: {st}\n" +
                $"qt: {qt}\n" +
                $"sens: 1e-{sens}\n" +
                $"\n" +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
