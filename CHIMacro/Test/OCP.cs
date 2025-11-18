namespace CHIMacro.Test
{
    public class OCPT : AbstractTest
    {
        public double st;
        public double eh;
        public double el;

        public OCPT()
        {
            tech = "ocpt";
            st = 100;
            eh = 10;
            el = -10;
            fileName = "Run unsaved";
        }

        public OCPT(double st, double eh, double el, string fileName)
        {
            tech = "ocpt";
            this.st = st;
            this.eh = eh;
            this.el = el;
            this.fileName = fileName;
        }

        public override string GetCommand()
        {
            return
                $"tech: ocpt\n" +
                $"st: {st}\n" +
                $"eh: {eh}\n" +
                $"el: {el}\n" +
                $"\n" +
                $"run\n" +
                $"save={fileName}\n" +
                $"tsave={fileName}\n";
        }
    }
}
