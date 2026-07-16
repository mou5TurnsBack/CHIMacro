namespace CHIMacro.Test
{
    public abstract class AbstractTest
    {
        public string tech;
        public string fileName;
        public enum PN { p, n };
        public enum Priority { time, potential };

        public abstract string GetCommand();
        public abstract string AutoNaming();
        public abstract void ChangeTo(AbstractTest gt);
    }

}
