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
        string macroPath = null;
        Test.AbstractTest[] testList = new Test.AbstractTest[1000];
        int testListIndex = 0;
        public static void Main(string[] args)
        {
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }

        private void readMacro(String path)
        {
            // Clear counters
            CP.countCP = 0;
            CV.countCV = 0;
            IMP.countIMP = 0;
            IT.countIT = 0;
            LSV.countLSV = 0;
            OCPT.countOCPT = 0;
            TAFEL.countTAFEL = 0;
            testListIndex = 0;

            Status cstatus = new Status();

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
                    testList[testListIndex] = cstatus.GetTest();
                    testListIndex++;
                }
                else if ((m = Regex.Match(trimmed, @"^(save|tsave)\s*[:=]\s*(.+)$")).Success)
                    testList[testListIndex - 1].fileName = m.Groups[2].Value;
                else if ((m = Regex.Match(trimmed, @"^folder\s*[:=]\s*(.+)$")).Success)
                    macroPath = m.Groups[1].Value;
            }
        }
        public MainForm()
        {
            InitializeComponent();
        }

        

        private void renewListBox()
        {
            // completely renew the ListBox
            // normally use add/insert/remove with AbstractTest, don't use this method
            listBoxTests.Items.Clear();
            foreach (AbstractTest test in testList)
                listBoxTests.Items.Add(test);
        }

        TestForms.FormCP formCP = new TestForms.FormCP();
        TestForms.FormCV formCV = new TestForms.FormCV();
        TestForms.FormIMP formIMP = new TestForms.FormIMP();
        TestForms.FormIT formIT = new TestForms.FormIT();
        TestForms.FormLSV formLSV = new TestForms.FormLSV();
        TestForms.FormOCPT formOCPT = new TestForms.FormOCPT();
        TestForms.FormTAFEL formTAFEL = new TestForms.FormTAFEL();
        private void MenuItemTCV_Click(object sender, EventArgs e)
        {
            formCV.ShowDialog();
        }

        private void MenuItemTLSV_Click(object sender, EventArgs e)
        {
            formLSV.ShowDialog();
        }

        private void MenuItemTTAFEL_Click(object sender, EventArgs e)
        {
            formTAFEL.ShowDialog();
        }

        private void MenuItemTIT_Click(object sender, EventArgs e)
        {
            formIT.ShowDialog();
        }

        private void MenuItemTIMP_Click(object sender, EventArgs e)
        {
            formIMP.ShowDialog();
        }

        private void MenuItemTCP_Click(object sender, EventArgs e)
        {
            formCP.ShowDialog();
        }

        private void MenuItemTOCPT_Click(object sender, EventArgs e)
        {
            formOCPT.ShowDialog();
        }
    }
}
