using CHIMacro.Test;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;

namespace CHIMacro
{
    public partial class MainForm : Form
    {
        string macroPath = "";
        string filePath = null;

        [STAThread]
        public static void Main(string[] args)
        {
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }

        TestForms.FormCP formCP;
        TestForms.FormCV formCV;
        TestForms.FormIMP formIMP;
        TestForms.FormIT formIT;
        TestForms.FormLSV formLSV;
        TestForms.FormOCPT formOCPT;
        TestForms.FormTAFEL formTAFEL;

        CP lastCP;
        CV lastCV;
        IMP lastIMP;
        IT lastIT;
        LSV lastLSV;
        OCPT lastOCPT;
        TAFEL lastTAFEL;

        public AbstractTest pointer;

        public MainForm()
        {
            formCP = new TestForms.FormCP(this);
            formCV = new TestForms.FormCV(this);
            formIMP = new TestForms.FormIMP(this);
            formIT = new TestForms.FormIT(this);
            formLSV = new TestForms.FormLSV(this);
            formOCPT = new TestForms.FormOCPT(this);
            formTAFEL = new TestForms.FormTAFEL(this);

            lastCP = new CP();
            lastCV = new CV();
            lastIMP = new IMP();
            lastIT = new IT();
            lastLSV = new LSV();
            lastOCPT = new OCPT();
            lastTAFEL = new TAFEL();
            InitializeComponent();
        }

        public enum FileNameValidity {
            Valid,
            Invalid_CHI,
            Invalid_System
        }

        private void readMacro(String path)
        {
            listBoxTests.Items.Clear();
            Status cstatus = new Status();
            bool isRun = false;
            bool isSaved = false;

            foreach (string line in File.ReadAllLines(path))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("#") || string.IsNullOrEmpty(trimmed))
                    continue;
                Match m;
                if ((m = Regex.Match(trimmed, @"^tech\s*[:=]\s*(.+)$")).Success)
                    cstatus.tech = m.Groups[1].Value.Trim();
                else if ((m = Regex.Match(trimmed, @"^ei\s*[:=]\s*(.+)$")).Success)
                    cstatus.ei = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^eh\s*[:=]\s*(.+)$")).Success)
                    cstatus.eh = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^el\s*[:=]\s*(.+)$")).Success)
                    cstatus.el = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^ef\s*[:=]\s*(.+)$")).Success)
                    cstatus.ef = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^pn\s*[:=]\s*(.+)$")).Success)
                    cstatus.pn = m.Groups[1].Value.Trim() == "p" ? AbstractTest.PN.p : AbstractTest.PN.n;
                else if ((m = Regex.Match(trimmed, @"^v\s*[:=]\s*(.+)$")).Success)
                    cstatus.v = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^cl\s*[:=]\s*(.+)$")).Success)
                    cstatus.cl = int.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^si\s*[:=]\s*(.+)$")).Success)
                    cstatus.si = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^qt\s*[:=]\s*(.+)$")).Success)
                    cstatus.qt = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^sens\s*[:=]\s*1e-(\d+)$")).Success)
                    cstatus.sens = int.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^st\s*[:=]\s*(.+)$")).Success)
                    cstatus.st = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^ht\s*[:=]\s*(.+)$")).Success)
                    cstatus.ht = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^fl\s*[:=]\s*(.+)$")).Success)
                    cstatus.fl = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^fh\s*[:=]\s*(.+)$")).Success)
                    cstatus.fh = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^amp\s*[:=]\s*(.+)$")).Success)
                    cstatus.amp = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^ic\s*[:=]\s*(.+)$")).Success)
                    cstatus.ic = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^ia\s*[:=]\s*(.+)$")).Success)
                    cstatus.ia = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^tc\s*[:=]\s*(.+)$")).Success)
                    cstatus.tc = double.Parse(m.Groups[1].Value);
                else if ((m = Regex.Match(trimmed, @"^ta\s*[:=]\s*(.+)$")).Success)
                    cstatus.ta = double.Parse(m.Groups[1].Value);
                else if (Regex.IsMatch(trimmed, @"^autosens$"))
                    cstatus.isAutosens = true;
                else if (Regex.IsMatch(trimmed, @"^impautosens$"))
                    cstatus.isImpAutosens = true;
                else if (Regex.IsMatch(trimmed, @"^priot$"))
                    cstatus.priority = AbstractTest.Priority.time;
                else if (Regex.IsMatch(trimmed, @"^prioe$"))
                    cstatus.priority = AbstractTest.Priority.potential;
                else if (Regex.IsMatch(trimmed, @"^run$"))
                {
                    isRun = true;
                    isSaved = false;
                }
                else if ((m = Regex.Match(trimmed, @"^(save|tsave)\s*[:=]\s*(.+)$")).Success)
                {
                    if (isRun & !isSaved)
                    {
                        cstatus.fileName = m.Groups[2].Value;
                        AddTest(cstatus.GetTest());
                        isSaved = true;
                    }
                    isRun = false;
                    // no else required
                }
                else if ((m = Regex.Match(trimmed, @"^folder\s*[:=]\s*(.+)$")).Success)
                    macroPath = m.Groups[1].Value;
            }

            textBoxMPath.Text = macroPath;
            filePath = path;
        }

        public static FileNameValidity CheckFileNameValidity(string fn)
        {
            if (fn.IndexOfAny(Path.GetInvalidFileNameChars()) != -1)
                return FileNameValidity.Invalid_System;
            else if (fn.IndexOf(".") != -1)
                return FileNameValidity.Invalid_CHI;
            else
                return FileNameValidity.Valid;
        }

        public static string AutoFixFileName(string fn)
        {
            return fn.Replace('.', '_').Trim();
        }

        public void AddTest(AbstractTest test)
        {
            listBoxTests.Items.Add(test);
            if (test is LSV lsv)
                lastLSV = lsv;
            else if (test is CV cv)
                lastCV = cv;
            else if (test is TAFEL tafel)
                lastTAFEL = tafel;
            else if (test is IT it)
                lastIT = it;
            else if (test is IMP imp)
                lastIMP = imp;
            else if (test is CP cp)
                lastCP = cp;
            else if (test is OCPT ocpt)
                lastOCPT = ocpt;
        }

        public void RefreshAll()
        {
            // Fix for the provided Refresh()
            for (int i = 0; i < listBoxTests.Items.Count; i++)
                listBoxTests.Items[i] = listBoxTests.Items[i];
        }
        private void MenuItemTCV_Click(object sender, EventArgs e)
        {
            pointer = new CV(lastCV);
            formCV.icv.ChangeTo(pointer);
            formCV.FillParameters();
            AddTest(pointer);
            formCV.ShowDialog();
        }
        private void MenuItemTLSV_Click(object sender, EventArgs e)
        {
            pointer = new LSV(lastLSV);
            formLSV.ilsv.ChangeTo(pointer);
            formLSV.FillParameters();
            AddTest(pointer);
            formLSV.ShowDialog();
        }
        private void MenuItemTTAFEL_Click(object sender, EventArgs e)
        {
            pointer = new TAFEL(lastTAFEL);
            formTAFEL.itafel.ChangeTo(pointer);
            formTAFEL.FillParameters();
            AddTest(pointer);
            formTAFEL.ShowDialog();
        }
        private void MenuItemTIT_Click(object sender, EventArgs e)
        {
            pointer = new IT(lastIT);
            formIT.iit.ChangeTo(pointer);
            formIT.FillParameters();
            AddTest(pointer);
            formIT.ShowDialog();
        }
        private void MenuItemTIMP_Click(object sender, EventArgs e)
        {
            pointer = new IMP(lastIMP);
            formIMP.iimp.ChangeTo(pointer);
            formIMP.FillParameters();
            AddTest(pointer);
            formIMP.ShowDialog();
        }
        private void MenuItemTCP_Click(object sender, EventArgs e)
        {
            pointer = new CP(lastCP);
            formCP.icp.ChangeTo(pointer);
            formCP.FillParameters();
            AddTest(pointer);
            formCP.ShowDialog();
        }
        private void MenuItemTOCPT_Click(object sender, EventArgs e)
        {
            pointer = new OCPT(lastOCPT);
            formOCPT.iocpt.ChangeTo(pointer);
            formOCPT.FillParameters();
            AddTest(pointer);
            formOCPT.ShowDialog();
        }

        private void ListBoxTests_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxTests.SelectedItem is AbstractTest test)
            {
                pointer = test;
                OpenTestEditForm(test);
            }
        }
        private void ListBoxMenuEdit_Click(object sender, EventArgs e)
        {
            if (listBoxTests.SelectedItem is AbstractTest test)
            {
                pointer = test;
                OpenTestEditForm(test);
            }
        }
        private void ListBoxMenuDelete_Click(object sender, EventArgs e)
        {
            if (listBoxTests.SelectedIndex != -1)
            {
                listBoxTests.Items.RemoveAt(listBoxTests.SelectedIndex);
            }
        }
        private void OpenTestEditForm(AbstractTest test)
        {
            if (test is CP cp)
            {
                formCP.icp.ChangeTo(cp);
                formCP.FillParameters();
                formCP.ShowDialog();
            }
            else if (test is CV cv)
            {
                formCV.icv.ChangeTo(cv);
                formCV.FillParameters();
                formCV.ShowDialog();
            }
            else if (test is IMP imp)
            {
                formIMP.iimp.ChangeTo(imp);
                formIMP.FillParameters();
                formIMP.ShowDialog();
            }
            else if (test is IT it)
            {
                formIT.iit.ChangeTo(it);
                formIT.FillParameters();
                formIT.ShowDialog();
            }
            else if (test is LSV lsv)
            {
                formLSV.ilsv.ChangeTo(lsv);
                formLSV.FillParameters();
                formLSV.ShowDialog();
            }
            else if (test is OCPT ocpt)
            {
                formOCPT.iocpt.ChangeTo(ocpt);
                formOCPT.FillParameters();
                formOCPT.ShowDialog();
            }
            else if (test is TAFEL tafel)
            {
                formTAFEL.itafel.ChangeTo(tafel);
                formTAFEL.FillParameters();
                formTAFEL.ShowDialog();
            }
        }

        private void MenuItemFRead_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Macro Text File|*.txt|Macro File|*.mcr|All Files|*.*";
            if (dlg.ShowDialog() == DialogResult.OK)
                readMacro(dlg.FileName);
        }

        private int dragStartIndex = -1;
        private Point mouseDownPoint;
        private void listBoxTests_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Button == MouseButtons.Left)
                {
                    dragStartIndex = listBoxTests.IndexFromPoint(e.Location);
                    mouseDownPoint = e.Location;
                }
            }
        }

        private void listBoxTests_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void listBoxTests_DragDrop(object sender, DragEventArgs e)
        {
            Point pt = listBoxTests.PointToClient(new Point(e.X, e.Y));
            int targetIndex = listBoxTests.IndexFromPoint(pt);
            if (targetIndex == ListBox.NoMatches)
                targetIndex = listBoxTests.Items.Count - 1;

            if (dragStartIndex >= 0 && dragStartIndex != targetIndex)
            {
                var item = listBoxTests.Items[dragStartIndex];
                listBoxTests.Items.RemoveAt(dragStartIndex);
                listBoxTests.Items.Insert(targetIndex, item);

                RefreshAll();
            }
            dragStartIndex = -1;
        }

        private void ListBoxMenuMTop_Click(object sender, EventArgs e)
        {
            if (listBoxTests.SelectedIndex != -1)
            {
                var item = listBoxTests.Items[listBoxTests.SelectedIndex];
                listBoxTests.Items.RemoveAt(listBoxTests.SelectedIndex);
                listBoxTests.Items.Insert(0, item);

                RefreshAll();
            }
        }

        private void ListBoxMenuMBottom_Click(object sender, EventArgs e)
        {
            if (listBoxTests.SelectedIndex != -1)
            {
                var item = listBoxTests.Items[listBoxTests.SelectedIndex];
                listBoxTests.Items.RemoveAt(listBoxTests.SelectedIndex);
                listBoxTests.Items.Insert(listBoxTests.Items.Count, item);

                RefreshAll();
            }
        }

        private void MenuItemFNew_Click(object sender, EventArgs e)
        {
            macroPath = "";
            filePath = null;
            listBoxTests.Items.Clear();
            textBoxMPath.Text = macroPath;
            
        }

        private void MenuItemFSave_Click(object sender, EventArgs e)
        {
            if (CheckDuplicateFileName())
                MessageBox.Show("Some file names are duplicated. Rename the colored items.", "Duplicated file name.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (CheckMPath())
            {
                if (filePath == null)
                {
                    OpenFileDialog dlg = new OpenFileDialog();
                    dlg.Filter = "Macro Text File|*.txt|Macro File|*.mcr";
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        filePath = dlg.FileName;
                        SaveFile(filePath);
                    }
                }
                else
                    SaveFile(filePath);
            }
        }

        private void MenuItemFSaveas_Click(object sender, EventArgs e)
        {
            if (CheckDuplicateFileName())
                MessageBox.Show("Some file names are duplicated. Rename the colored items.", "Duplicated file name.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (CheckMPath())
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "Macro Text File|*.txt|Macro File|*.mcr";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    filePath = dlg.FileName;
                    SaveFile(filePath);
                }
            }
        }

        private bool CheckMPath()
        {
            bool isEmpty = macroPath == "";
            if (isEmpty) MessageBox.Show("Save path for the data files is empty.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return !isEmpty;
        }

        private void SaveFile(string path)
        {
            macroPath = textBoxMPath.Text;
            
            List<string> outputLines = new List<string>();

            outputLines.Add("# Input file folder below, no point is allowed");
            outputLines.Add($"folder:{macroPath}");
            outputLines.Add("# Click 'Test' to test syntax");
            outputLines.Add("# Click 'Run Macro' to begin the batch test\n\n");

            foreach (var item in listBoxTests.Items)
            {
                if (item is AbstractTest test)
                {
                    string cmdText = test.GetCommand();
                    string[] cmdLines = cmdText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    outputLines.AddRange(cmdLines);
                }
            }
            File.WriteAllLines(path, outputLines.ToArray(), Encoding.UTF8);
        }

        private void buttonMPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Save data files to";
            if (!string.IsNullOrEmpty(macroPath)) fbd.SelectedPath = macroPath;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                macroPath = fbd.SelectedPath;
                textBoxMPath.Text = macroPath;
            }
        }

        private void listBoxTests_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragStartIndex == -1 || e.Button != MouseButtons.Left)
                return;
            int dx = Math.Abs(e.X - mouseDownPoint.X);
            int dy = Math.Abs(e.Y - mouseDownPoint.Y);

            int dragX = SystemInformation.DragSize.Width;
            int dragY = SystemInformation.DragSize.Height;
            if (dx > dragX || dy > dragY)
            {
                var dragItem = listBoxTests.Items[dragStartIndex];
                listBoxTests.DoDragDrop(dragItem, DragDropEffects.Move);
                dragStartIndex = -1;
            }
        }

        private Dictionary<string, Color> dupFileColorMap = new Dictionary<string, Color>();
        private readonly Color[] markColors = new Color[]
        {
            Color.FromArgb(255,200,200), // #FFC8C8
            Color.FromArgb(200,230,255), // #C8E6FF
            Color.FromArgb(220,255,200), // #DCFFC8
            Color.FromArgb(255,240,180), // #FFF0B4
            Color.FromArgb(240,200,255), // #F0C8FF
            Color.FromArgb(255,210,170), // #FFD2AA
            Color.FromArgb(190,245,230), // #BEF5E6
            Color.FromArgb(250,220,255), // #FADCFF
            Color.FromArgb(235,245,180), // #EBF5B4
            Color.FromArgb(255,190,220), // #FFBEDC
            Color.FromArgb(205,220,255), // #CDDCFF
            Color.FromArgb(255,230,200), // #FFE6C8
            Color.FromArgb(210,250,225), // #D2FAE1
            Color.FromArgb(245,225,190), // #F5E1BE
            Color.FromArgb(225,210,250), // #E1D2FA
            Color.FromArgb(255,215,235), // #FFD7EB
            Color.FromArgb(200,240,210), // #C8F0D2
            Color.FromArgb(240,235,200), // #F0EBC8
            Color.FromArgb(230,205,245), // #E6CDF5
            Color.FromArgb(250,210,200)  // #FAD2C8
        };

        public bool CheckDuplicateFileName()
        {
            bool isDuplicated = false;
            dupFileColorMap.Clear();
            Dictionary<string, List<AbstractTest>> fileGroups = new Dictionary<string, List<AbstractTest>>();

            foreach (var obj in listBoxTests.Items)
            {
                if (obj is AbstractTest test)
                {
                    string fn = test.fileName ?? string.Empty;
                    if (!fileGroups.ContainsKey(fn))
                        fileGroups[fn] = new List<AbstractTest>();
                    fileGroups[fn].Add(test);
                }
            }

            int colorIdx = 0;
            foreach (var pair in fileGroups)
            {
                // only color pair with more than one item
                if (pair.Value.Count > 1)
                {
                    isDuplicated = true;
                    Color c = markColors[colorIdx % markColors.Length];
                    dupFileColorMap[pair.Key] = c;
                    colorIdx++;
                }
            }

            listBoxTests.Invalidate();
            return isDuplicated;
        }

        private void listBoxTests_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listBoxTests.Items.Count) return;
            var item = listBoxTests.Items[e.Index] as AbstractTest;

            Color backColor = Color.White;
            if (item != null && dupFileColorMap.ContainsKey(item.fileName))
            {
                backColor = dupFileColorMap[item.fileName];
            }

            // selected item color override
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                backColor = SystemColors.Highlight;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            using (SolidBrush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(listBoxTests.GetItemText(item), e.Font, textBrush, e.Bounds.X, e.Bounds.Y);
            }
            e.DrawFocusRectangle();
        }



    }
}
