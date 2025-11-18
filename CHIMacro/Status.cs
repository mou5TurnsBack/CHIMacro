namespace CHIMacro.Test
{
    public class Status
    {
        public string tech;
        // possible parameters
        public double ei;
        public double eh;
        public double el;
        public double ef;
        public double fl;
        public double fh;
        public double amp;
        public double ic;
        public double ia;
        public double tc;
        public double ta;
        public double v;
        public double si;
        public double qt;
        public double st;
        public double ht;
        public int cl;
        public int sens;
        public bool isAutosens;
        public bool isImpAutosens;
        public AbstractTest.PN pn;
        public AbstractTest.Priority priority;
        public string fileName;

        public Status()
        {
            // default status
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

        public Status(AbstractTest test)
        {
            this.ChangeTo(test);
        }

        public void ChangeTo(AbstractTest atest)
        {
            tech = atest.tech;
            fileName = atest.fileName;

            if (atest is LSV lsv)
            {
                ei = lsv.ei;
                ef = lsv.ef;
                v = lsv.v;
                si = lsv.si;
                qt = lsv.qt;
                sens = lsv.sens;
                isAutosens = lsv.isAutosens;
            }
            else if (atest is CV cv)
            {
                ei = cv.ei;
                eh = cv.eh;
                el = cv.el;
                pn = cv.pn;
                v = cv.v;
                cl = cv.cl;
                si = cv.si;
                qt = cv.qt;
                sens = cv.sens;
                isAutosens = cv.isAutosens;
            }
            else if (atest is TAFEL tafel)
            {
                ei = tafel.ei;
                ef = tafel.ef;
                cl = tafel.cl;
                ht = tafel.ht;
                v = tafel.v;
                qt = tafel.qt;
                sens = tafel.sens;
                isAutosens = tafel.isAutosens;
            }
            else if (atest is IT it)
            {
                ei = it.ei;
                si = it.si;
                st = it.st;
                qt = it.qt;
                sens = it.sens;
            }
            else if (atest is IMP imp)
            {
                ei = imp.ei;
                fl = imp.fl;
                fh = imp.fh;
                amp = imp.amp;
                qt = imp.qt;
                sens = imp.sens;
                isImpAutosens = imp.isImpAutosens;
            }
            else if (atest is CP cp)
            {
                ic = cp.ic;
                ia = cp.ia;
                eh = cp.eh;
                el = cp.el;
                tc = cp.tc;
                ta = cp.ta;
                pn = cp.pn;
                si = cp.si;
                cl = cp.cl;
                priority = cp.priority;
            }
            else if (atest is OCPT ocpt)
            {
                st = ocpt.st;
                eh = ocpt.eh;
                el = ocpt.el;
            }
        }

        public AbstractTest GetTest()
        {
            switch (tech)
            {
                case "lsv":
                    return new LSV(ei, ef, v, si, qt, sens, isAutosens, fileName);
                case "cv":
                    return new CV(ei, eh, el, pn, v, cl, si, qt, sens, isAutosens, fileName);
                case "tafel":
                    return new TAFEL(ei, ef, cl, ht, v, qt, sens, isAutosens, fileName);
                case "i-t":
                    return new IT(ei, si, st, qt, sens, fileName);
                case "imp":
                    return new IMP(ei, fl, fh, amp, qt, sens, isImpAutosens, fileName);
                case "cp":
                    return new CP(ic, ia, eh, el, tc, ta, pn, si, cl, priority, fileName);
                case "ocpt":
                    return new OCPT(st, eh, el, fileName);
                default:
                    // this should not be executed
                    return new LSV(ei, ef, v, si, qt, sens, isAutosens, fileName);
            }
        }
    }
}
